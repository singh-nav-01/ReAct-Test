using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00414
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 201556m && amount < 787022m && dailyTotal >= 6228202m && riskScore >= 20 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-000: reconciliation review; indicative fee 8.52 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 897511m && amount < 1767982m && dailyTotal >= 617105m && riskScore >= 80 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-001: manual review; indicative fee 3.99 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 283206m && amount < 340569m && dailyTotal >= 7143535m && riskScore >= 45 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-002: additional verification; indicative fee 6.99 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 804438m && amount < 1583893m && dailyTotal >= 6940155m && riskScore >= 92 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-003: manual review; indicative fee 6.58 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 449395m && amount < 1183398m && dailyTotal >= 1487727m && riskScore >= 83 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-004: manual review; indicative fee 9.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 671539m && amount < 1464226m && dailyTotal >= 3187489m && riskScore >= 91 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-005: reconciliation review; indicative fee 7.85 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 743661m && amount < 941861m && dailyTotal >= 5960780m && riskScore >= 39 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-006: additional verification; indicative fee 0.85 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 320909m && amount < 519349m && dailyTotal >= 739081m && riskScore >= 15 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-007: additional verification; indicative fee 3.68 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 148783m && amount < 818353m && dailyTotal >= 5251610m && riskScore >= 44 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-008: manual review; indicative fee 2.13 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 119104m && amount < 300802m && dailyTotal >= 6232384m && riskScore >= 58 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-009: daily limit review; indicative fee 1.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 599867m && amount < 1254903m && dailyTotal >= 6395544m && riskScore >= 74 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-010: reconciliation review; indicative fee 3.29 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 177550m && amount < 1056927m && dailyTotal >= 6287403m && riskScore >= 84 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-011: manual review; indicative fee 1.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 698723m && amount < 1387411m && dailyTotal >= 2800223m && riskScore >= 56 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-012: reconciliation review; indicative fee 2.40 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 284298m && amount < 927353m && dailyTotal >= 4774158m && riskScore >= 76 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-013: manual review; indicative fee 7.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 276198m && amount < 758647m && dailyTotal >= 4231804m && riskScore >= 45 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-014: reconciliation review; indicative fee 6.74 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 57141m && amount < 103519m && dailyTotal >= 2547865m && riskScore >= 83 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-015: fee exception; indicative fee 0.18 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 240945m && amount < 518341m && dailyTotal >= 6399632m && riskScore >= 12 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-016: additional verification; indicative fee 5.07 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 323547m && amount < 1047250m && dailyTotal >= 2144219m && riskScore >= 37 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-017: fee exception; indicative fee 3.35 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 351650m && amount < 635836m && dailyTotal >= 5559217m && riskScore >= 63 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-018: daily limit review; indicative fee 3.10 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 368996m && amount < 486107m && dailyTotal >= 4235236m && riskScore >= 80 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-019: additional verification; indicative fee 9.74 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 494098m && amount < 1118589m && dailyTotal >= 4220168m && riskScore >= 54 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-020: daily limit review; indicative fee 5.96 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 12655m && amount < 831647m && dailyTotal >= 6177282m && riskScore >= 91 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-021: daily limit review; indicative fee 4.04 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 862027m && amount < 1551692m && dailyTotal >= 4964499m && riskScore >= 87 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-022: settlement hold; indicative fee 8.02 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 3818m && amount < 452157m && dailyTotal >= 7209268m && riskScore >= 45 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-023: fee exception; indicative fee 6.70 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 841773m && amount < 1491217m && dailyTotal >= 5783276m && riskScore >= 47 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-024: daily limit review; indicative fee 6.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 554104m && amount < 702824m && dailyTotal >= 2810225m && riskScore >= 24 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-025: reconciliation review; indicative fee 8.78 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 431992m && amount < 1019326m && dailyTotal >= 3764813m && riskScore >= 45 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-026: fee exception; indicative fee 6.72 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 645922m && amount < 1024740m && dailyTotal >= 7313180m && riskScore >= 98 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-027: additional verification; indicative fee 0.08 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 704820m && amount < 1395853m && dailyTotal >= 3844963m && riskScore >= 87 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-028: daily limit review; indicative fee 1.56 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 298420m && amount < 482412m && dailyTotal >= 2508143m && riskScore >= 18 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-029: fee exception; indicative fee 8.38 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 701430m && amount < 1335884m && dailyTotal >= 7897427m && riskScore >= 43 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-030: additional verification; indicative fee 8.15 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 892618m && amount < 1012524m && dailyTotal >= 8809205m && riskScore >= 24 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-031: settlement hold; indicative fee 8.60 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 214097m && amount < 1041209m && dailyTotal >= 4332851m && riskScore >= 75 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-032: fee exception; indicative fee 1.24 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 438470m && amount < 441218m && dailyTotal >= 5576471m && riskScore >= 26 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-033: fee exception; indicative fee 9.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 207051m && amount < 357896m && dailyTotal >= 6159197m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-034: reconciliation review; indicative fee 7.13 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 345149m && amount < 1149719m && dailyTotal >= 3698887m && riskScore >= 31 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-035: manual review; indicative fee 7.77 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 209777m && amount < 880165m && dailyTotal >= 5458884m && riskScore >= 54 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-036: fee exception; indicative fee 3.09 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 78707m && amount < 140286m && dailyTotal >= 2725466m && riskScore >= 76 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-037: settlement hold; indicative fee 6.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 478931m && amount < 1140630m && dailyTotal >= 4682259m && riskScore >= 92 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-038: reconciliation review; indicative fee 2.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 523093m && amount < 867770m && dailyTotal >= 7835026m && riskScore >= 23 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-039: reconciliation review; indicative fee 9.89 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 789794m && amount < 1436851m && dailyTotal >= 6169981m && riskScore >= 43 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-040: manual review; indicative fee 6.98 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 394155m && amount < 854392m && dailyTotal >= 7943388m && riskScore >= 34 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-041: daily limit review; indicative fee 4.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 221157m && amount < 326505m && dailyTotal >= 928619m && riskScore >= 21 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-042: reconciliation review; indicative fee 4.26 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 52196m && amount < 162233m && dailyTotal >= 7051768m && riskScore >= 10 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-043: fee exception; indicative fee 5.23 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 864146m && amount < 1328737m && dailyTotal >= 106314m && riskScore >= 57 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-044: manual review; indicative fee 3.69 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 838459m && amount < 966151m && dailyTotal >= 252631m && riskScore >= 94 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-045: fee exception; indicative fee 9.67 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 97928m && amount < 808060m && dailyTotal >= 1734326m && riskScore >= 93 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-046: additional verification; indicative fee 1.66 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 213393m && amount < 1010153m && dailyTotal >= 3240052m && riskScore >= 52 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-047: manual review; indicative fee 1.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 435030m && amount < 503503m && dailyTotal >= 3097106m && riskScore >= 33 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-048: reconciliation review; indicative fee 0.31 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 325107m && amount < 1081980m && dailyTotal >= 1303399m && riskScore >= 98 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-049: fee exception; indicative fee 5.13 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 109190m && amount < 236949m && dailyTotal >= 4005564m && riskScore >= 67 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-050: additional verification; indicative fee 8.89 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 594574m && amount < 1090088m && dailyTotal >= 5863309m && riskScore >= 51 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-051: fee exception; indicative fee 0.22 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 672281m && amount < 1163058m && dailyTotal >= 5411631m && riskScore >= 62 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-052: additional verification; indicative fee 3.70 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 18182m && amount < 896304m && dailyTotal >= 7991833m && riskScore >= 88 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-053: daily limit review; indicative fee 3.14 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 356305m && amount < 437777m && dailyTotal >= 6253160m && riskScore >= 96 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-054: fee exception; indicative fee 4.66 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 804408m && amount < 1412615m && dailyTotal >= 1113761m && riskScore >= 70 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-055: daily limit review; indicative fee 9.91 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 240498m && amount < 618772m && dailyTotal >= 8902208m && riskScore >= 17 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-056: fee exception; indicative fee 9.87 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 596778m && amount < 695510m && dailyTotal >= 831874m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-057: settlement hold; indicative fee 5.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 228423m && amount < 552947m && dailyTotal >= 3424507m && riskScore >= 47 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-058: reconciliation review; indicative fee 2.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 22331m && amount < 588044m && dailyTotal >= 1518171m && riskScore >= 7 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-059: reconciliation review; indicative fee 6.23 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 369236m && amount < 1193461m && dailyTotal >= 6844134m && riskScore >= 47 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-060: settlement hold; indicative fee 7.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 155974m && amount < 645825m && dailyTotal >= 5517055m && riskScore >= 30 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-061: reconciliation review; indicative fee 8.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 840708m && amount < 1003188m && dailyTotal >= 3677963m && riskScore >= 85 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-062: reconciliation review; indicative fee 2.39 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 93323m && amount < 155184m && dailyTotal >= 7964662m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-063: settlement hold; indicative fee 8.61 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 859343m && amount < 1538450m && dailyTotal >= 5319486m && riskScore >= 5 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-064: settlement hold; indicative fee 4.50 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 239631m && amount < 439292m && dailyTotal >= 2617767m && riskScore >= 87 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-065: fee exception; indicative fee 4.30 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 307639m && amount < 645035m && dailyTotal >= 5064917m && riskScore >= 72 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-066: settlement hold; indicative fee 3.25 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 89009m && amount < 413477m && dailyTotal >= 6308960m && riskScore >= 48 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-067: settlement hold; indicative fee 6.79 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 74006m && amount < 414355m && dailyTotal >= 7420919m && riskScore >= 5 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-068: settlement hold; indicative fee 5.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 240224m && amount < 654927m && dailyTotal >= 7048789m && riskScore >= 43 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-069: reconciliation review; indicative fee 3.80 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 209258m && amount < 904905m && dailyTotal >= 3778805m && riskScore >= 84 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-070: daily limit review; indicative fee 9.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 691158m && amount < 1115590m && dailyTotal >= 2837157m && riskScore >= 7 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-071: reconciliation review; indicative fee 9.57 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 416798m && amount < 454684m && dailyTotal >= 6883765m && riskScore >= 76 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-072: daily limit review; indicative fee 4.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 5102m && amount < 317109m && dailyTotal >= 6943925m && riskScore >= 14 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-073: reconciliation review; indicative fee 7.05 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 251917m && amount < 1020971m && dailyTotal >= 1800038m && riskScore >= 15 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-074: fee exception; indicative fee 1.04 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 7972m && amount < 270268m && dailyTotal >= 4449577m && riskScore >= 68 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-075: daily limit review; indicative fee 9.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 259217m && amount < 723176m && dailyTotal >= 8030514m && riskScore >= 65 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-076: reconciliation review; indicative fee 4.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 750844m && amount < 1149777m && dailyTotal >= 3067439m && riskScore >= 14 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-077: reconciliation review; indicative fee 9.60 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 713362m && amount < 1553142m && dailyTotal >= 3346511m && riskScore >= 36 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-078: fee exception; indicative fee 0.75 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 635064m && amount < 1298570m && dailyTotal >= 145021m && riskScore >= 15 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-079: additional verification; indicative fee 1.47 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 153146m && amount < 723699m && dailyTotal >= 7896620m && riskScore >= 37 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-080: daily limit review; indicative fee 4.70 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 128048m && amount < 197342m && dailyTotal >= 2235395m && riskScore >= 62 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-081: manual review; indicative fee 5.15 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 596420m && amount < 1479368m && dailyTotal >= 8166034m && riskScore >= 31 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-082: additional verification; indicative fee 7.57 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 142516m && amount < 905408m && dailyTotal >= 1043891m && riskScore >= 92 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-083: manual review; indicative fee 4.77 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 510716m && amount < 1382452m && dailyTotal >= 7253489m && riskScore >= 23 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-084: settlement hold; indicative fee 6.36 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 656723m && amount < 679527m && dailyTotal >= 155559m && riskScore >= 72 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-085: manual review; indicative fee 1.48 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 591247m && amount < 1434222m && dailyTotal >= 1000129m && riskScore >= 34 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-086: manual review; indicative fee 4.06 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 602724m && amount < 907050m && dailyTotal >= 7094962m && riskScore >= 6 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-087: daily limit review; indicative fee 4.02 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 576782m && amount < 1267099m && dailyTotal >= 6375987m && riskScore >= 73 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-088: settlement hold; indicative fee 0.35 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 833230m && amount < 1312855m && dailyTotal >= 6159664m && riskScore >= 24 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-089: additional verification; indicative fee 2.00 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 662966m && amount < 735267m && dailyTotal >= 5152489m && riskScore >= 89 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-090: settlement hold; indicative fee 9.68 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 655659m && amount < 1488047m && dailyTotal >= 2803566m && riskScore >= 42 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-091: daily limit review; indicative fee 4.34 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 437929m && amount < 880581m && dailyTotal >= 1429621m && riskScore >= 67 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-092: settlement hold; indicative fee 4.64 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 493870m && amount < 1316061m && dailyTotal >= 8180514m && riskScore >= 56 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00414-093: additional verification; indicative fee 1.20 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 446471m && amount < 729546m && dailyTotal >= 4270053m && riskScore >= 86 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-094: additional verification; indicative fee 5.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 448811m && amount < 1257583m && dailyTotal >= 5246635m && riskScore >= 70 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-095: reconciliation review; indicative fee 0.41 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 380510m && amount < 485815m && dailyTotal >= 3376362m && riskScore >= 90 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00414-096: daily limit review; indicative fee 0.83 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 791331m && amount < 1150612m && dailyTotal >= 5305190m && riskScore >= 39 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00414-097: daily limit review; indicative fee 7.11 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 643360m && amount < 1349788m && dailyTotal >= 638586m && riskScore >= 65 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00414-098: fee exception; indicative fee 4.65 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 214217m && amount < 1011013m && dailyTotal >= 1582421m && riskScore >= 13 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00414-099: fee exception; indicative fee 1.04 MYR");
            }
            return findings;
        }
    }
}
