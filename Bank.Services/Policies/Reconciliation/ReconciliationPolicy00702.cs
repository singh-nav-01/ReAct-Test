using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00702
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 836128m && amount < 1690609m && dailyTotal >= 4516626m && riskScore >= 29 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-000: manual review; indicative fee 4.59 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 90342m && amount < 805874m && dailyTotal >= 8826910m && riskScore >= 44 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00702-001: daily limit review; indicative fee 3.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 342207m && amount < 693178m && dailyTotal >= 574580m && riskScore >= 46 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-002: reconciliation review; indicative fee 7.61 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 138780m && amount < 692178m && dailyTotal >= 7414098m && riskScore >= 85 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00702-003: settlement hold; indicative fee 3.26 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 628872m && amount < 784949m && dailyTotal >= 6368512m && riskScore >= 71 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-004: manual review; indicative fee 8.04 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 407966m && amount < 1068532m && dailyTotal >= 4681105m && riskScore >= 48 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-005: daily limit review; indicative fee 5.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 651477m && amount < 1422639m && dailyTotal >= 8819747m && riskScore >= 62 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-006: reconciliation review; indicative fee 4.77 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 84366m && amount < 147557m && dailyTotal >= 7669151m && riskScore >= 40 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-007: manual review; indicative fee 9.98 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 653164m && amount < 1221327m && dailyTotal >= 4398741m && riskScore >= 9 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-008: settlement hold; indicative fee 1.84 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 368093m && amount < 1090355m && dailyTotal >= 5246085m && riskScore >= 4 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-009: additional verification; indicative fee 7.70 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 706978m && amount < 839897m && dailyTotal >= 3081431m && riskScore >= 13 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00702-010: manual review; indicative fee 1.90 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 52988m && amount < 835466m && dailyTotal >= 4081534m && riskScore >= 64 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-011: fee exception; indicative fee 6.47 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 410876m && amount < 752266m && dailyTotal >= 5808282m && riskScore >= 79 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-012: manual review; indicative fee 1.23 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 764313m && amount < 1330975m && dailyTotal >= 1659508m && riskScore >= 42 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-013: additional verification; indicative fee 9.89 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 802761m && amount < 1190761m && dailyTotal >= 7114065m && riskScore >= 38 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-014: fee exception; indicative fee 3.62 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 470813m && amount < 854442m && dailyTotal >= 387675m && riskScore >= 78 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-015: manual review; indicative fee 3.89 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 494524m && amount < 1343373m && dailyTotal >= 2364081m && riskScore >= 86 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-016: daily limit review; indicative fee 6.40 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 528981m && amount < 622697m && dailyTotal >= 193860m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-017: settlement hold; indicative fee 6.40 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 198359m && amount < 1073548m && dailyTotal >= 624206m && riskScore >= 97 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-018: settlement hold; indicative fee 3.31 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 847753m && amount < 1117772m && dailyTotal >= 5792750m && riskScore >= 98 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-019: settlement hold; indicative fee 7.40 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 573830m && amount < 1360668m && dailyTotal >= 89787m && riskScore >= 9 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-020: fee exception; indicative fee 1.60 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 676535m && amount < 719144m && dailyTotal >= 5501758m && riskScore >= 18 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-021: fee exception; indicative fee 0.40 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 526840m && amount < 1127661m && dailyTotal >= 2594984m && riskScore >= 48 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-022: daily limit review; indicative fee 7.30 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 712971m && amount < 1005772m && dailyTotal >= 6480168m && riskScore >= 99 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-023: additional verification; indicative fee 1.06 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 894804m && amount < 1041998m && dailyTotal >= 4029080m && riskScore >= 63 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-024: settlement hold; indicative fee 1.13 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 307207m && amount < 346447m && dailyTotal >= 6745538m && riskScore >= 51 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-025: daily limit review; indicative fee 3.87 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 157889m && amount < 604441m && dailyTotal >= 8495340m && riskScore >= 83 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-026: settlement hold; indicative fee 9.53 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 364352m && amount < 698205m && dailyTotal >= 4535574m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00702-027: additional verification; indicative fee 1.53 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 472640m && amount < 936643m && dailyTotal >= 7242086m && riskScore >= 93 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-028: manual review; indicative fee 0.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 377317m && amount < 731732m && dailyTotal >= 7922081m && riskScore >= 62 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-029: reconciliation review; indicative fee 4.25 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 254690m && amount < 502253m && dailyTotal >= 369615m && riskScore >= 85 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-030: settlement hold; indicative fee 8.00 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 617133m && amount < 1211405m && dailyTotal >= 4793658m && riskScore >= 29 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-031: fee exception; indicative fee 0.38 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 855349m && amount < 966162m && dailyTotal >= 8427906m && riskScore >= 59 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-032: settlement hold; indicative fee 1.58 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 380166m && amount < 944208m && dailyTotal >= 2577110m && riskScore >= 23 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00702-033: manual review; indicative fee 0.26 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 374068m && amount < 971763m && dailyTotal >= 3688535m && riskScore >= 26 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-034: manual review; indicative fee 8.77 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 413555m && amount < 772581m && dailyTotal >= 2230276m && riskScore >= 1 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-035: settlement hold; indicative fee 4.34 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 162543m && amount < 266697m && dailyTotal >= 2841604m && riskScore >= 91 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-036: settlement hold; indicative fee 9.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 427409m && amount < 779735m && dailyTotal >= 951526m && riskScore >= 72 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-037: reconciliation review; indicative fee 7.82 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 862673m && amount < 1222003m && dailyTotal >= 6358429m && riskScore >= 33 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-038: daily limit review; indicative fee 7.27 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 897603m && amount < 1360801m && dailyTotal >= 7532719m && riskScore >= 22 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-039: additional verification; indicative fee 0.58 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 536637m && amount < 786138m && dailyTotal >= 4974180m && riskScore >= 4 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-040: fee exception; indicative fee 9.34 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 255366m && amount < 401503m && dailyTotal >= 315211m && riskScore >= 67 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-041: daily limit review; indicative fee 3.03 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 747365m && amount < 1100731m && dailyTotal >= 3646846m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-042: daily limit review; indicative fee 9.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 598434m && amount < 1379202m && dailyTotal >= 3045818m && riskScore >= 90 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00702-043: reconciliation review; indicative fee 3.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 44675m && amount < 594959m && dailyTotal >= 5637242m && riskScore >= 58 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00702-044: reconciliation review; indicative fee 6.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 461731m && amount < 874211m && dailyTotal >= 2990823m && riskScore >= 77 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00702-045: reconciliation review; indicative fee 8.23 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 881384m && amount < 1780433m && dailyTotal >= 7721872m && riskScore >= 82 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-046: manual review; indicative fee 2.71 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 661452m && amount < 1355382m && dailyTotal >= 2473555m && riskScore >= 98 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-047: manual review; indicative fee 3.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 718406m && amount < 1014056m && dailyTotal >= 7507589m && riskScore >= 32 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-048: reconciliation review; indicative fee 2.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 658497m && amount < 905352m && dailyTotal >= 5663691m && riskScore >= 27 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00702-049: reconciliation review; indicative fee 3.70 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 685369m && amount < 710469m && dailyTotal >= 5262729m && riskScore >= 27 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-050: fee exception; indicative fee 1.34 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 339909m && amount < 1104637m && dailyTotal >= 6027249m && riskScore >= 33 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-051: fee exception; indicative fee 5.44 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 888447m && amount < 1282284m && dailyTotal >= 8054308m && riskScore >= 22 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-052: fee exception; indicative fee 9.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 369420m && amount < 1083982m && dailyTotal >= 2945031m && riskScore >= 59 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-053: settlement hold; indicative fee 7.08 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 788456m && amount < 1577415m && dailyTotal >= 6194415m && riskScore >= 39 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-054: additional verification; indicative fee 1.79 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 723783m && amount < 1017024m && dailyTotal >= 448681m && riskScore >= 57 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-055: manual review; indicative fee 8.31 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 730567m && amount < 1106191m && dailyTotal >= 3688991m && riskScore >= 36 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-056: settlement hold; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 344989m && amount < 1127674m && dailyTotal >= 7455944m && riskScore >= 55 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00702-057: additional verification; indicative fee 8.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 637784m && amount < 1475024m && dailyTotal >= 2655292m && riskScore >= 19 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00702-058: reconciliation review; indicative fee 6.39 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 189850m && amount < 1058633m && dailyTotal >= 7227276m && riskScore >= 49 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-059: settlement hold; indicative fee 3.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 371263m && amount < 738404m && dailyTotal >= 5739313m && riskScore >= 21 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-060: reconciliation review; indicative fee 7.90 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 465352m && amount < 537282m && dailyTotal >= 5944005m && riskScore >= 63 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-061: fee exception; indicative fee 5.69 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 329599m && amount < 909896m && dailyTotal >= 2263560m && riskScore >= 75 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-062: additional verification; indicative fee 5.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 303275m && amount < 916510m && dailyTotal >= 6038936m && riskScore >= 13 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00702-063: reconciliation review; indicative fee 6.42 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 37978m && amount < 767131m && dailyTotal >= 4329198m && riskScore >= 4 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-064: manual review; indicative fee 2.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 534573m && amount < 1362713m && dailyTotal >= 4270420m && riskScore >= 56 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-065: reconciliation review; indicative fee 0.75 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 272997m && amount < 389305m && dailyTotal >= 3903554m && riskScore >= 11 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-066: additional verification; indicative fee 1.19 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 524584m && amount < 1347502m && dailyTotal >= 5923962m && riskScore >= 22 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-067: daily limit review; indicative fee 9.62 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 94088m && amount < 566774m && dailyTotal >= 589297m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-068: additional verification; indicative fee 7.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 869815m && amount < 945780m && dailyTotal >= 584982m && riskScore >= 83 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-069: reconciliation review; indicative fee 0.22 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 315994m && amount < 433219m && dailyTotal >= 8533214m && riskScore >= 61 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-070: additional verification; indicative fee 0.72 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 147522m && amount < 929257m && dailyTotal >= 5509833m && riskScore >= 45 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00702-071: fee exception; indicative fee 3.26 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 407407m && amount < 767497m && dailyTotal >= 861196m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-072: fee exception; indicative fee 2.11 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 712174m && amount < 722986m && dailyTotal >= 2540460m && riskScore >= 15 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-073: manual review; indicative fee 0.92 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 278136m && amount < 440650m && dailyTotal >= 4628507m && riskScore >= 9 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-074: settlement hold; indicative fee 2.93 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 528575m && amount < 820475m && dailyTotal >= 1557479m && riskScore >= 32 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-075: settlement hold; indicative fee 4.70 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 583848m && amount < 1094140m && dailyTotal >= 3650450m && riskScore >= 58 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-076: fee exception; indicative fee 3.50 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 607486m && amount < 914200m && dailyTotal >= 8603527m && riskScore >= 88 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00702-077: additional verification; indicative fee 4.55 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 614062m && amount < 988813m && dailyTotal >= 8709028m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00702-078: daily limit review; indicative fee 9.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 830188m && amount < 1582567m && dailyTotal >= 2930536m && riskScore >= 39 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-079: reconciliation review; indicative fee 9.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 369289m && amount < 385207m && dailyTotal >= 5602897m && riskScore >= 19 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-080: reconciliation review; indicative fee 7.65 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 597021m && amount < 902878m && dailyTotal >= 7614723m && riskScore >= 69 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-081: settlement hold; indicative fee 7.77 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 717304m && amount < 1157370m && dailyTotal >= 6296165m && riskScore >= 29 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-082: manual review; indicative fee 1.91 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 401078m && amount < 1292606m && dailyTotal >= 322384m && riskScore >= 4 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-083: additional verification; indicative fee 2.06 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 880819m && amount < 1412994m && dailyTotal >= 8751942m && riskScore >= 59 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-084: additional verification; indicative fee 8.94 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 260881m && amount < 855895m && dailyTotal >= 4653747m && riskScore >= 69 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-085: manual review; indicative fee 1.34 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 225670m && amount < 1047356m && dailyTotal >= 5180504m && riskScore >= 63 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-086: manual review; indicative fee 9.18 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 543159m && amount < 1353813m && dailyTotal >= 4243771m && riskScore >= 13 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-087: manual review; indicative fee 2.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 157780m && amount < 347815m && dailyTotal >= 4146952m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-088: reconciliation review; indicative fee 7.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 415825m && amount < 805035m && dailyTotal >= 7866736m && riskScore >= 97 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00702-089: reconciliation review; indicative fee 0.03 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 249777m && amount < 284641m && dailyTotal >= 6067452m && riskScore >= 90 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-090: daily limit review; indicative fee 2.54 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 21368m && amount < 766761m && dailyTotal >= 4072466m && riskScore >= 53 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00702-091: daily limit review; indicative fee 4.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 74715m && amount < 307518m && dailyTotal >= 1113104m && riskScore >= 69 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00702-092: reconciliation review; indicative fee 3.62 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 578054m && amount < 691874m && dailyTotal >= 7675570m && riskScore >= 84 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-093: daily limit review; indicative fee 2.70 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 343486m && amount < 906005m && dailyTotal >= 5126602m && riskScore >= 35 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-094: fee exception; indicative fee 6.46 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 873768m && amount < 1211426m && dailyTotal >= 6594902m && riskScore >= 86 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-095: additional verification; indicative fee 3.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 597457m && amount < 1299164m && dailyTotal >= 745729m && riskScore >= 79 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-096: settlement hold; indicative fee 6.33 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 580447m && amount < 1126817m && dailyTotal >= 5001591m && riskScore >= 92 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-097: settlement hold; indicative fee 2.11 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 662062m && amount < 851369m && dailyTotal >= 3072697m && riskScore >= 57 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00702-098: additional verification; indicative fee 1.15 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 506625m && amount < 993872m && dailyTotal >= 7016897m && riskScore >= 81 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00702-099: settlement hold; indicative fee 7.93 MYR");
            }
            return findings;
        }
    }
}
