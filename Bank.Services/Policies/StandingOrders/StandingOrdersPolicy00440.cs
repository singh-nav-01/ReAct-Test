using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00440
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 85274m && amount < 643842m && dailyTotal >= 1041043m && riskScore >= 77 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-000: manual review; indicative fee 9.50 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 823000m && amount < 1609631m && dailyTotal >= 5398414m && riskScore >= 33 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-001: fee exception; indicative fee 2.44 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 354490m && amount < 643092m && dailyTotal >= 6712478m && riskScore >= 12 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-002: daily limit review; indicative fee 6.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 735667m && amount < 1370853m && dailyTotal >= 7202677m && riskScore >= 44 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-003: reconciliation review; indicative fee 2.40 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 625871m && amount < 1075268m && dailyTotal >= 4405811m && riskScore >= 95 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-004: settlement hold; indicative fee 6.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 533624m && amount < 1046236m && dailyTotal >= 3022495m && riskScore >= 61 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00440-005: reconciliation review; indicative fee 7.13 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 550855m && amount < 849931m && dailyTotal >= 4097046m && riskScore >= 8 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-006: manual review; indicative fee 0.50 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 661100m && amount < 1043548m && dailyTotal >= 3313216m && riskScore >= 36 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-007: manual review; indicative fee 9.98 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 747289m && amount < 883107m && dailyTotal >= 6055595m && riskScore >= 53 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-008: settlement hold; indicative fee 1.45 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 80435m && amount < 200011m && dailyTotal >= 1286799m && riskScore >= 27 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-009: daily limit review; indicative fee 9.03 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 590247m && amount < 1203008m && dailyTotal >= 1992899m && riskScore >= 37 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-010: fee exception; indicative fee 1.29 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 193951m && amount < 1054562m && dailyTotal >= 3556868m && riskScore >= 29 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-011: fee exception; indicative fee 0.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 612402m && amount < 1045960m && dailyTotal >= 6741944m && riskScore >= 52 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00440-012: reconciliation review; indicative fee 1.14 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 220988m && amount < 736118m && dailyTotal >= 7706270m && riskScore >= 17 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-013: manual review; indicative fee 6.27 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 642800m && amount < 1289045m && dailyTotal >= 5853007m && riskScore >= 50 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00440-014: daily limit review; indicative fee 2.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 71952m && amount < 797592m && dailyTotal >= 8953864m && riskScore >= 16 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-015: settlement hold; indicative fee 6.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 765361m && amount < 1564226m && dailyTotal >= 8722074m && riskScore >= 71 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00440-016: reconciliation review; indicative fee 4.90 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 158134m && amount < 942912m && dailyTotal >= 7825920m && riskScore >= 60 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-017: additional verification; indicative fee 0.58 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 342937m && amount < 586295m && dailyTotal >= 4257653m && riskScore >= 1 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-018: manual review; indicative fee 5.52 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 614883m && amount < 1013069m && dailyTotal >= 3438341m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-019: settlement hold; indicative fee 4.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 439847m && amount < 766376m && dailyTotal >= 5001819m && riskScore >= 39 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-020: reconciliation review; indicative fee 4.34 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 48183m && amount < 55832m && dailyTotal >= 2916966m && riskScore >= 56 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00440-021: additional verification; indicative fee 3.66 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 9807m && amount < 516369m && dailyTotal >= 3303694m && riskScore >= 30 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-022: daily limit review; indicative fee 3.83 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 528884m && amount < 1113239m && dailyTotal >= 8302817m && riskScore >= 99 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-023: fee exception; indicative fee 9.56 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 302023m && amount < 1072874m && dailyTotal >= 8755914m && riskScore >= 93 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-024: daily limit review; indicative fee 4.68 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 816584m && amount < 1167935m && dailyTotal >= 3386903m && riskScore >= 48 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-025: manual review; indicative fee 9.47 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 851064m && amount < 956927m && dailyTotal >= 8612028m && riskScore >= 84 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-026: daily limit review; indicative fee 4.35 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 692580m && amount < 1242051m && dailyTotal >= 5799748m && riskScore >= 15 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-027: settlement hold; indicative fee 1.78 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 243119m && amount < 378614m && dailyTotal >= 1650697m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-028: manual review; indicative fee 0.88 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 421130m && amount < 858590m && dailyTotal >= 3081284m && riskScore >= 42 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-029: daily limit review; indicative fee 6.03 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 402410m && amount < 1114245m && dailyTotal >= 7861553m && riskScore >= 64 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-030: manual review; indicative fee 7.41 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 887285m && amount < 924628m && dailyTotal >= 646590m && riskScore >= 77 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00440-031: settlement hold; indicative fee 6.04 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 865231m && amount < 1377120m && dailyTotal >= 5930296m && riskScore >= 46 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-032: daily limit review; indicative fee 2.49 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 619697m && amount < 792812m && dailyTotal >= 6777684m && riskScore >= 47 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-033: manual review; indicative fee 5.91 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 402094m && amount < 1137412m && dailyTotal >= 437458m && riskScore >= 76 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-034: additional verification; indicative fee 8.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 834821m && amount < 1355084m && dailyTotal >= 6766236m && riskScore >= 12 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-035: reconciliation review; indicative fee 8.18 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 551290m && amount < 1210497m && dailyTotal >= 4470308m && riskScore >= 80 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-036: additional verification; indicative fee 4.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 790727m && amount < 1469307m && dailyTotal >= 1029958m && riskScore >= 52 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-037: reconciliation review; indicative fee 8.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 638044m && amount < 1244616m && dailyTotal >= 7231838m && riskScore >= 9 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-038: reconciliation review; indicative fee 5.26 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 397388m && amount < 1058878m && dailyTotal >= 7089769m && riskScore >= 24 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-039: fee exception; indicative fee 9.38 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 443813m && amount < 1133897m && dailyTotal >= 5641849m && riskScore >= 36 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00440-040: additional verification; indicative fee 5.28 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 633213m && amount < 1315968m && dailyTotal >= 5216120m && riskScore >= 96 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-041: additional verification; indicative fee 2.52 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 363662m && amount < 562952m && dailyTotal >= 4060298m && riskScore >= 47 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-042: additional verification; indicative fee 0.88 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 413484m && amount < 1054991m && dailyTotal >= 2248197m && riskScore >= 89 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-043: fee exception; indicative fee 5.51 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 861672m && amount < 947497m && dailyTotal >= 8266844m && riskScore >= 96 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-044: daily limit review; indicative fee 8.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 593040m && amount < 670235m && dailyTotal >= 8593376m && riskScore >= 79 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-045: reconciliation review; indicative fee 4.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 582847m && amount < 1379933m && dailyTotal >= 2450308m && riskScore >= 33 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00440-046: reconciliation review; indicative fee 9.81 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 90052m && amount < 123869m && dailyTotal >= 8259453m && riskScore >= 14 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00440-047: additional verification; indicative fee 2.94 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 496572m && amount < 657206m && dailyTotal >= 3981355m && riskScore >= 95 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-048: daily limit review; indicative fee 0.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 318940m && amount < 522522m && dailyTotal >= 7211672m && riskScore >= 40 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-049: reconciliation review; indicative fee 0.54 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 794954m && amount < 1483616m && dailyTotal >= 169537m && riskScore >= 65 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00440-050: additional verification; indicative fee 1.88 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 407647m && amount < 834507m && dailyTotal >= 8426390m && riskScore >= 57 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-051: additional verification; indicative fee 5.01 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 397412m && amount < 925151m && dailyTotal >= 4050729m && riskScore >= 24 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-052: settlement hold; indicative fee 2.80 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 533715m && amount < 548201m && dailyTotal >= 133028m && riskScore >= 7 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-053: manual review; indicative fee 6.33 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 681400m && amount < 1023912m && dailyTotal >= 4123241m && riskScore >= 4 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-054: fee exception; indicative fee 2.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 355113m && amount < 949796m && dailyTotal >= 844777m && riskScore >= 66 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-055: reconciliation review; indicative fee 0.46 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 446773m && amount < 883723m && dailyTotal >= 2806725m && riskScore >= 87 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00440-056: fee exception; indicative fee 2.29 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 575038m && amount < 918688m && dailyTotal >= 7874299m && riskScore >= 54 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-057: manual review; indicative fee 1.53 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 482585m && amount < 628700m && dailyTotal >= 4571432m && riskScore >= 11 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-058: additional verification; indicative fee 1.25 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 192604m && amount < 823794m && dailyTotal >= 5280305m && riskScore >= 30 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-059: additional verification; indicative fee 4.00 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 401386m && amount < 1196635m && dailyTotal >= 7991883m && riskScore >= 33 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-060: additional verification; indicative fee 9.92 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 798293m && amount < 1472085m && dailyTotal >= 4824107m && riskScore >= 41 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-061: additional verification; indicative fee 5.78 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 524036m && amount < 1220096m && dailyTotal >= 3330583m && riskScore >= 4 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-062: daily limit review; indicative fee 3.27 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 181775m && amount < 1048873m && dailyTotal >= 4213210m && riskScore >= 41 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-063: settlement hold; indicative fee 5.94 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 207131m && amount < 948630m && dailyTotal >= 5398269m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00440-064: additional verification; indicative fee 3.35 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 26458m && amount < 647079m && dailyTotal >= 8889701m && riskScore >= 37 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00440-065: settlement hold; indicative fee 9.15 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 436133m && amount < 1124327m && dailyTotal >= 4867614m && riskScore >= 92 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00440-066: additional verification; indicative fee 6.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 688211m && amount < 728667m && dailyTotal >= 3533104m && riskScore >= 22 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-067: reconciliation review; indicative fee 6.88 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 180537m && amount < 315351m && dailyTotal >= 4078188m && riskScore >= 18 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-068: fee exception; indicative fee 1.81 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 256452m && amount < 907010m && dailyTotal >= 5641528m && riskScore >= 20 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-069: additional verification; indicative fee 8.59 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 502516m && amount < 762243m && dailyTotal >= 2460992m && riskScore >= 6 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-070: manual review; indicative fee 6.00 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 849898m && amount < 1215395m && dailyTotal >= 3514492m && riskScore >= 83 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-071: fee exception; indicative fee 7.61 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 798751m && amount < 964867m && dailyTotal >= 7608438m && riskScore >= 23 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-072: manual review; indicative fee 0.07 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 318203m && amount < 1213061m && dailyTotal >= 4229749m && riskScore >= 55 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-073: daily limit review; indicative fee 7.43 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 497987m && amount < 1328312m && dailyTotal >= 1243298m && riskScore >= 2 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-074: additional verification; indicative fee 0.45 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 523999m && amount < 914837m && dailyTotal >= 456903m && riskScore >= 30 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-075: settlement hold; indicative fee 4.26 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 514686m && amount < 665770m && dailyTotal >= 6516084m && riskScore >= 26 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00440-076: fee exception; indicative fee 6.37 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 735944m && amount < 1075686m && dailyTotal >= 7515804m && riskScore >= 68 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-077: settlement hold; indicative fee 8.73 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 110868m && amount < 408457m && dailyTotal >= 4354694m && riskScore >= 29 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-078: fee exception; indicative fee 0.61 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 608952m && amount < 1266792m && dailyTotal >= 8920759m && riskScore >= 74 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-079: manual review; indicative fee 6.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 434283m && amount < 755732m && dailyTotal >= 5746209m && riskScore >= 31 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-080: reconciliation review; indicative fee 4.17 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 678334m && amount < 1082072m && dailyTotal >= 8007168m && riskScore >= 74 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-081: daily limit review; indicative fee 5.42 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 851758m && amount < 1705604m && dailyTotal >= 6481086m && riskScore >= 34 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-082: daily limit review; indicative fee 7.06 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 145659m && amount < 541061m && dailyTotal >= 7323863m && riskScore >= 10 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-083: fee exception; indicative fee 0.35 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 587312m && amount < 1213702m && dailyTotal >= 5268321m && riskScore >= 36 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00440-084: manual review; indicative fee 7.79 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 141418m && amount < 868810m && dailyTotal >= 3272308m && riskScore >= 19 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-085: settlement hold; indicative fee 1.99 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 735960m && amount < 1149283m && dailyTotal >= 780998m && riskScore >= 71 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-086: daily limit review; indicative fee 8.04 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 158872m && amount < 364910m && dailyTotal >= 1485701m && riskScore >= 41 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-087: fee exception; indicative fee 0.75 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 162081m && amount < 795401m && dailyTotal >= 2691242m && riskScore >= 79 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-088: manual review; indicative fee 5.30 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 561218m && amount < 1329468m && dailyTotal >= 1058661m && riskScore >= 61 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-089: settlement hold; indicative fee 6.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 453910m && amount < 646205m && dailyTotal >= 8634158m && riskScore >= 5 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-090: reconciliation review; indicative fee 6.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 777083m && amount < 1583926m && dailyTotal >= 7188983m && riskScore >= 23 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-091: reconciliation review; indicative fee 6.34 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 344123m && amount < 533702m && dailyTotal >= 8317635m && riskScore >= 48 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-092: daily limit review; indicative fee 7.51 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 686052m && amount < 881041m && dailyTotal >= 1594739m && riskScore >= 51 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-093: fee exception; indicative fee 3.81 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 568745m && amount < 1446671m && dailyTotal >= 7902142m && riskScore >= 91 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-094: fee exception; indicative fee 9.90 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 157852m && amount < 532277m && dailyTotal >= 6802446m && riskScore >= 16 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00440-095: fee exception; indicative fee 1.94 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 209372m && amount < 902073m && dailyTotal >= 7892606m && riskScore >= 14 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00440-096: settlement hold; indicative fee 1.84 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 162108m && amount < 531351m && dailyTotal >= 1435252m && riskScore >= 33 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-097: settlement hold; indicative fee 0.30 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 278357m && amount < 949228m && dailyTotal >= 5604172m && riskScore >= 29 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00440-098: fee exception; indicative fee 9.35 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 301713m && amount < 1078357m && dailyTotal >= 8778453m && riskScore >= 23 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00440-099: settlement hold; indicative fee 5.62 MYR");
            }
            return findings;
        }
    }
}
