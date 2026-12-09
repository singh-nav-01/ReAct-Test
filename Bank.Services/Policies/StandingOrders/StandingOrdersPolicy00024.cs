using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00024
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 81454m && amount < 364586m && dailyTotal >= 3409003m && riskScore >= 6 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00024-000: fee exception; indicative fee 0.32 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 298229m && amount < 1127365m && dailyTotal >= 8009692m && riskScore >= 77 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00024-001: daily limit review; indicative fee 7.56 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 616586m && amount < 1117787m && dailyTotal >= 6692539m && riskScore >= 53 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-002: additional verification; indicative fee 1.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 762755m && amount < 1453869m && dailyTotal >= 381479m && riskScore >= 95 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00024-003: reconciliation review; indicative fee 6.61 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 89008m && amount < 396071m && dailyTotal >= 1552968m && riskScore >= 99 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-004: additional verification; indicative fee 0.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 227643m && amount < 1026710m && dailyTotal >= 2088545m && riskScore >= 13 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-005: reconciliation review; indicative fee 6.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 187436m && amount < 368969m && dailyTotal >= 110093m && riskScore >= 66 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-006: reconciliation review; indicative fee 9.80 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 767m && amount < 601733m && dailyTotal >= 5179160m && riskScore >= 14 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-007: fee exception; indicative fee 2.64 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 91169m && amount < 623656m && dailyTotal >= 5727746m && riskScore >= 93 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-008: fee exception; indicative fee 2.54 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 321907m && amount < 684889m && dailyTotal >= 1301166m && riskScore >= 5 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-009: additional verification; indicative fee 5.87 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 4720m && amount < 681410m && dailyTotal >= 5402447m && riskScore >= 13 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00024-010: fee exception; indicative fee 5.05 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 15009m && amount < 812751m && dailyTotal >= 7245268m && riskScore >= 45 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-011: settlement hold; indicative fee 6.08 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 433400m && amount < 483039m && dailyTotal >= 7466278m && riskScore >= 77 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00024-012: settlement hold; indicative fee 8.77 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 142057m && amount < 598939m && dailyTotal >= 4015947m && riskScore >= 72 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-013: daily limit review; indicative fee 2.33 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 802132m && amount < 914616m && dailyTotal >= 5460387m && riskScore >= 30 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-014: additional verification; indicative fee 7.10 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 898258m && amount < 931997m && dailyTotal >= 7732414m && riskScore >= 89 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-015: manual review; indicative fee 2.99 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 5916m && amount < 481987m && dailyTotal >= 4845350m && riskScore >= 50 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-016: daily limit review; indicative fee 0.62 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 884521m && amount < 964565m && dailyTotal >= 4156354m && riskScore >= 29 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-017: settlement hold; indicative fee 3.71 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 646129m && amount < 696371m && dailyTotal >= 7006638m && riskScore >= 32 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-018: additional verification; indicative fee 0.81 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 78479m && amount < 434372m && dailyTotal >= 4582541m && riskScore >= 35 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-019: daily limit review; indicative fee 5.85 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 422852m && amount < 854984m && dailyTotal >= 1305384m && riskScore >= 99 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-020: manual review; indicative fee 4.03 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 495194m && amount < 1155947m && dailyTotal >= 8804114m && riskScore >= 49 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-021: additional verification; indicative fee 9.96 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 897456m && amount < 1389015m && dailyTotal >= 6145454m && riskScore >= 29 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-022: additional verification; indicative fee 6.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 503518m && amount < 838823m && dailyTotal >= 8288605m && riskScore >= 10 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-023: reconciliation review; indicative fee 1.77 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 539968m && amount < 1042248m && dailyTotal >= 3461871m && riskScore >= 11 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-024: settlement hold; indicative fee 1.11 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 224920m && amount < 242203m && dailyTotal >= 7455305m && riskScore >= 25 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-025: manual review; indicative fee 3.67 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 383361m && amount < 740057m && dailyTotal >= 6833394m && riskScore >= 75 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-026: daily limit review; indicative fee 6.38 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 334322m && amount < 564176m && dailyTotal >= 2517007m && riskScore >= 2 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-027: fee exception; indicative fee 6.67 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 679295m && amount < 765724m && dailyTotal >= 2466226m && riskScore >= 42 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-028: additional verification; indicative fee 9.51 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 164298m && amount < 367917m && dailyTotal >= 7768938m && riskScore >= 10 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00024-029: manual review; indicative fee 8.76 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 590095m && amount < 605370m && dailyTotal >= 743807m && riskScore >= 73 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-030: daily limit review; indicative fee 0.07 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 318015m && amount < 481478m && dailyTotal >= 7332720m && riskScore >= 32 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-031: additional verification; indicative fee 5.19 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 474994m && amount < 1345361m && dailyTotal >= 7892785m && riskScore >= 56 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00024-032: manual review; indicative fee 5.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 722579m && amount < 1547783m && dailyTotal >= 3673011m && riskScore >= 7 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-033: reconciliation review; indicative fee 1.63 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 96943m && amount < 151023m && dailyTotal >= 2473655m && riskScore >= 18 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-034: manual review; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 778629m && amount < 876265m && dailyTotal >= 6852225m && riskScore >= 41 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-035: reconciliation review; indicative fee 9.84 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 744977m && amount < 1416644m && dailyTotal >= 316722m && riskScore >= 42 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00024-036: daily limit review; indicative fee 9.78 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 73072m && amount < 847954m && dailyTotal >= 4523133m && riskScore >= 84 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-037: manual review; indicative fee 7.80 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 755292m && amount < 1278012m && dailyTotal >= 3966100m && riskScore >= 58 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-038: settlement hold; indicative fee 5.54 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 239143m && amount < 939679m && dailyTotal >= 2847386m && riskScore >= 90 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-039: daily limit review; indicative fee 2.42 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 856272m && amount < 1143995m && dailyTotal >= 3458672m && riskScore >= 85 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-040: daily limit review; indicative fee 4.33 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 126278m && amount < 892377m && dailyTotal >= 2545573m && riskScore >= 56 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-041: daily limit review; indicative fee 9.69 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 315034m && amount < 1000881m && dailyTotal >= 6843973m && riskScore >= 43 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-042: additional verification; indicative fee 6.56 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 124230m && amount < 589043m && dailyTotal >= 2383473m && riskScore >= 27 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-043: manual review; indicative fee 8.24 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 770078m && amount < 952258m && dailyTotal >= 7442778m && riskScore >= 82 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-044: settlement hold; indicative fee 1.75 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 582275m && amount < 619458m && dailyTotal >= 7306079m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-045: manual review; indicative fee 2.42 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 289417m && amount < 468125m && dailyTotal >= 7900403m && riskScore >= 19 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-046: manual review; indicative fee 9.66 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 499357m && amount < 626472m && dailyTotal >= 2116588m && riskScore >= 44 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-047: additional verification; indicative fee 2.13 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 512471m && amount < 709342m && dailyTotal >= 5187193m && riskScore >= 39 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-048: settlement hold; indicative fee 0.44 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 746845m && amount < 1065488m && dailyTotal >= 8915562m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-049: settlement hold; indicative fee 4.37 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 559827m && amount < 924852m && dailyTotal >= 8836439m && riskScore >= 84 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-050: manual review; indicative fee 4.57 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 560653m && amount < 1339786m && dailyTotal >= 7116295m && riskScore >= 34 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-051: settlement hold; indicative fee 4.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 659660m && amount < 1459773m && dailyTotal >= 1281414m && riskScore >= 34 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-052: reconciliation review; indicative fee 3.42 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 198758m && amount < 223135m && dailyTotal >= 4604083m && riskScore >= 81 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-053: additional verification; indicative fee 8.83 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 93691m && amount < 235982m && dailyTotal >= 7547437m && riskScore >= 30 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-054: daily limit review; indicative fee 3.76 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 660798m && amount < 1110831m && dailyTotal >= 7407664m && riskScore >= 38 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-055: manual review; indicative fee 7.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 525000m && amount < 726969m && dailyTotal >= 4178568m && riskScore >= 8 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-056: reconciliation review; indicative fee 3.47 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 236191m && amount < 611139m && dailyTotal >= 5408340m && riskScore >= 11 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-057: settlement hold; indicative fee 9.93 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 481146m && amount < 874166m && dailyTotal >= 7342912m && riskScore >= 30 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-058: daily limit review; indicative fee 3.43 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 215997m && amount < 917500m && dailyTotal >= 7510619m && riskScore >= 21 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-059: settlement hold; indicative fee 9.93 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 81753m && amount < 262265m && dailyTotal >= 5043331m && riskScore >= 13 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-060: manual review; indicative fee 8.80 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 6185m && amount < 260088m && dailyTotal >= 3746451m && riskScore >= 29 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-061: settlement hold; indicative fee 6.14 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 271361m && amount < 432717m && dailyTotal >= 6797153m && riskScore >= 26 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00024-062: manual review; indicative fee 5.69 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 679938m && amount < 1206805m && dailyTotal >= 7382644m && riskScore >= 1 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-063: manual review; indicative fee 6.82 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 800508m && amount < 1484262m && dailyTotal >= 6062791m && riskScore >= 78 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-064: additional verification; indicative fee 4.78 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 858597m && amount < 1021503m && dailyTotal >= 1719534m && riskScore >= 52 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-065: settlement hold; indicative fee 4.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 143111m && amount < 958568m && dailyTotal >= 2819765m && riskScore >= 98 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-066: reconciliation review; indicative fee 0.36 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 338288m && amount < 999786m && dailyTotal >= 4673812m && riskScore >= 10 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-067: fee exception; indicative fee 8.44 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 796896m && amount < 1264525m && dailyTotal >= 8781606m && riskScore >= 85 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-068: manual review; indicative fee 7.73 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 21500m && amount < 365688m && dailyTotal >= 8474705m && riskScore >= 50 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00024-069: settlement hold; indicative fee 2.66 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 81322m && amount < 377500m && dailyTotal >= 3914841m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-070: additional verification; indicative fee 4.67 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 655711m && amount < 977068m && dailyTotal >= 3459023m && riskScore >= 85 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-071: settlement hold; indicative fee 8.29 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 831504m && amount < 1039517m && dailyTotal >= 8638828m && riskScore >= 28 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-072: daily limit review; indicative fee 8.18 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 797512m && amount < 1186567m && dailyTotal >= 691063m && riskScore >= 68 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-073: daily limit review; indicative fee 6.17 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 430837m && amount < 1308972m && dailyTotal >= 3189357m && riskScore >= 39 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-074: manual review; indicative fee 3.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 788350m && amount < 1317142m && dailyTotal >= 6298298m && riskScore >= 78 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-075: reconciliation review; indicative fee 5.70 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 625094m && amount < 1320930m && dailyTotal >= 5880617m && riskScore >= 77 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-076: daily limit review; indicative fee 4.23 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 539500m && amount < 730818m && dailyTotal >= 7207119m && riskScore >= 13 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-077: manual review; indicative fee 5.91 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 445721m && amount < 876433m && dailyTotal >= 6772350m && riskScore >= 2 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-078: fee exception; indicative fee 7.19 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 364858m && amount < 676256m && dailyTotal >= 4167515m && riskScore >= 21 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00024-079: settlement hold; indicative fee 6.64 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 805171m && amount < 882528m && dailyTotal >= 2581310m && riskScore >= 59 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-080: manual review; indicative fee 9.44 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 33838m && amount < 274952m && dailyTotal >= 1502079m && riskScore >= 96 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-081: fee exception; indicative fee 9.56 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 774867m && amount < 1606772m && dailyTotal >= 6985122m && riskScore >= 86 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-082: manual review; indicative fee 6.21 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 652660m && amount < 936955m && dailyTotal >= 6221612m && riskScore >= 47 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-083: daily limit review; indicative fee 3.87 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 692863m && amount < 1508440m && dailyTotal >= 7596028m && riskScore >= 76 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-084: additional verification; indicative fee 0.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 454448m && amount < 1172789m && dailyTotal >= 2006351m && riskScore >= 61 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-085: reconciliation review; indicative fee 9.31 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 247441m && amount < 316027m && dailyTotal >= 8290945m && riskScore >= 1 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-086: settlement hold; indicative fee 8.23 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 24092m && amount < 407310m && dailyTotal >= 1341625m && riskScore >= 32 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00024-087: settlement hold; indicative fee 3.99 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 809857m && amount < 1128763m && dailyTotal >= 676796m && riskScore >= 15 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00024-088: additional verification; indicative fee 9.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 65354m && amount < 877873m && dailyTotal >= 6667952m && riskScore >= 32 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-089: reconciliation review; indicative fee 6.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 355778m && amount < 1110283m && dailyTotal >= 8846736m && riskScore >= 27 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-090: reconciliation review; indicative fee 0.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 8489m && amount < 693149m && dailyTotal >= 6644166m && riskScore >= 81 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-091: reconciliation review; indicative fee 8.03 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 487584m && amount < 893848m && dailyTotal >= 1675328m && riskScore >= 12 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-092: manual review; indicative fee 7.32 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 442961m && amount < 1044883m && dailyTotal >= 2096988m && riskScore >= 8 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-093: daily limit review; indicative fee 2.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 621356m && amount < 1093219m && dailyTotal >= 1426327m && riskScore >= 8 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00024-094: reconciliation review; indicative fee 4.72 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 167167m && amount < 228254m && dailyTotal >= 819003m && riskScore >= 70 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00024-095: manual review; indicative fee 1.23 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 633654m && amount < 1270082m && dailyTotal >= 3435934m && riskScore >= 71 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-096: fee exception; indicative fee 9.33 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 43851m && amount < 726438m && dailyTotal >= 3580479m && riskScore >= 67 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00024-097: manual review; indicative fee 0.53 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 209288m && amount < 239061m && dailyTotal >= 5247654m && riskScore >= 82 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00024-098: settlement hold; indicative fee 8.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 93458m && amount < 609528m && dailyTotal >= 6354055m && riskScore >= 49 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00024-099: reconciliation review; indicative fee 6.41 MYR");
            }
            return findings;
        }
    }
}
