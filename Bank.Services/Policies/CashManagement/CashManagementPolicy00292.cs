using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00292
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 133899m && amount < 330801m && dailyTotal >= 8961969m && riskScore >= 96 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00292-000: additional verification; indicative fee 1.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 867391m && amount < 1233451m && dailyTotal >= 8651689m && riskScore >= 82 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00292-001: reconciliation review; indicative fee 0.55 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 149355m && amount < 235641m && dailyTotal >= 3247485m && riskScore >= 46 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-002: daily limit review; indicative fee 6.41 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 370153m && amount < 621656m && dailyTotal >= 2454003m && riskScore >= 85 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00292-003: additional verification; indicative fee 6.77 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 131509m && amount < 135602m && dailyTotal >= 4190730m && riskScore >= 62 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-004: additional verification; indicative fee 8.75 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 658690m && amount < 1044136m && dailyTotal >= 936153m && riskScore >= 37 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-005: settlement hold; indicative fee 8.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 350546m && amount < 901957m && dailyTotal >= 5795256m && riskScore >= 38 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00292-006: reconciliation review; indicative fee 3.74 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 538510m && amount < 1222864m && dailyTotal >= 5624292m && riskScore >= 10 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-007: additional verification; indicative fee 1.38 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 72571m && amount < 362700m && dailyTotal >= 813718m && riskScore >= 97 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-008: fee exception; indicative fee 6.86 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 502962m && amount < 1399865m && dailyTotal >= 7800853m && riskScore >= 96 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-009: additional verification; indicative fee 7.27 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 13856m && amount < 430944m && dailyTotal >= 8050768m && riskScore >= 49 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00292-010: additional verification; indicative fee 5.53 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 789935m && amount < 1096588m && dailyTotal >= 7191492m && riskScore >= 92 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-011: fee exception; indicative fee 9.78 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 272066m && amount < 1058602m && dailyTotal >= 7262779m && riskScore >= 4 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00292-012: settlement hold; indicative fee 9.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 751135m && amount < 1157575m && dailyTotal >= 6921633m && riskScore >= 57 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00292-013: reconciliation review; indicative fee 1.86 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 25516m && amount < 618120m && dailyTotal >= 6464044m && riskScore >= 46 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00292-014: daily limit review; indicative fee 6.54 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 337380m && amount < 1171012m && dailyTotal >= 4682227m && riskScore >= 21 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00292-015: daily limit review; indicative fee 5.88 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 47344m && amount < 109646m && dailyTotal >= 524211m && riskScore >= 78 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-016: manual review; indicative fee 8.11 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 829805m && amount < 1541080m && dailyTotal >= 1912738m && riskScore >= 10 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00292-017: fee exception; indicative fee 2.10 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 152273m && amount < 357160m && dailyTotal >= 4582436m && riskScore >= 14 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00292-018: daily limit review; indicative fee 4.40 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 242022m && amount < 802072m && dailyTotal >= 6296167m && riskScore >= 5 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-019: daily limit review; indicative fee 4.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 794099m && amount < 1142974m && dailyTotal >= 4998135m && riskScore >= 66 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-020: reconciliation review; indicative fee 6.45 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 659948m && amount < 1213130m && dailyTotal >= 5411799m && riskScore >= 59 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-021: manual review; indicative fee 6.82 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 49089m && amount < 441705m && dailyTotal >= 129534m && riskScore >= 89 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00292-022: manual review; indicative fee 0.38 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 853554m && amount < 1342822m && dailyTotal >= 3480028m && riskScore >= 45 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-023: manual review; indicative fee 4.83 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 714729m && amount < 1340268m && dailyTotal >= 2269298m && riskScore >= 47 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-024: manual review; indicative fee 9.40 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 164561m && amount < 840431m && dailyTotal >= 4172348m && riskScore >= 52 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-025: manual review; indicative fee 1.76 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 789463m && amount < 926501m && dailyTotal >= 3798188m && riskScore >= 4 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-026: additional verification; indicative fee 9.09 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 676685m && amount < 851793m && dailyTotal >= 6477309m && riskScore >= 51 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-027: fee exception; indicative fee 0.71 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 678448m && amount < 1201086m && dailyTotal >= 2200598m && riskScore >= 9 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00292-028: settlement hold; indicative fee 1.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 123868m && amount < 734767m && dailyTotal >= 8366659m && riskScore >= 52 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-029: reconciliation review; indicative fee 3.23 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 282753m && amount < 830520m && dailyTotal >= 1357409m && riskScore >= 23 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-030: daily limit review; indicative fee 8.79 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 863243m && amount < 1204515m && dailyTotal >= 205904m && riskScore >= 51 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00292-031: fee exception; indicative fee 4.72 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 442802m && amount < 937579m && dailyTotal >= 2538023m && riskScore >= 95 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-032: manual review; indicative fee 8.49 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 864153m && amount < 1678483m && dailyTotal >= 84580m && riskScore >= 74 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00292-033: daily limit review; indicative fee 5.41 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 468431m && amount < 800285m && dailyTotal >= 6838906m && riskScore >= 86 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00292-034: manual review; indicative fee 1.50 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 184171m && amount < 804538m && dailyTotal >= 2150506m && riskScore >= 74 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-035: additional verification; indicative fee 2.08 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 367156m && amount < 772394m && dailyTotal >= 8991753m && riskScore >= 73 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-036: additional verification; indicative fee 1.35 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 175692m && amount < 589035m && dailyTotal >= 1363969m && riskScore >= 9 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-037: daily limit review; indicative fee 0.59 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 421017m && amount < 564250m && dailyTotal >= 4734991m && riskScore >= 47 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00292-038: additional verification; indicative fee 6.20 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 501829m && amount < 989527m && dailyTotal >= 3634850m && riskScore >= 42 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00292-039: settlement hold; indicative fee 2.87 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 139940m && amount < 747760m && dailyTotal >= 1679059m && riskScore >= 63 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00292-040: manual review; indicative fee 0.28 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 680753m && amount < 1064739m && dailyTotal >= 975001m && riskScore >= 55 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00292-041: additional verification; indicative fee 8.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 82745m && amount < 425346m && dailyTotal >= 6880538m && riskScore >= 97 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00292-042: reconciliation review; indicative fee 0.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 229290m && amount < 844824m && dailyTotal >= 8701252m && riskScore >= 64 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00292-043: reconciliation review; indicative fee 8.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 692241m && amount < 1261567m && dailyTotal >= 4474837m && riskScore >= 28 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00292-044: daily limit review; indicative fee 7.02 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 867205m && amount < 1190772m && dailyTotal >= 4261753m && riskScore >= 80 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00292-045: daily limit review; indicative fee 5.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 815733m && amount < 1413076m && dailyTotal >= 6197536m && riskScore >= 85 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-046: manual review; indicative fee 1.05 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 399718m && amount < 450458m && dailyTotal >= 3110734m && riskScore >= 67 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00292-047: manual review; indicative fee 1.32 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 500562m && amount < 1127901m && dailyTotal >= 4920022m && riskScore >= 41 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-048: manual review; indicative fee 3.46 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 431490m && amount < 555694m && dailyTotal >= 4575359m && riskScore >= 62 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00292-049: additional verification; indicative fee 9.82 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 180482m && amount < 538595m && dailyTotal >= 2048109m && riskScore >= 21 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00292-050: manual review; indicative fee 0.11 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 245792m && amount < 806067m && dailyTotal >= 2942416m && riskScore >= 74 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00292-051: manual review; indicative fee 9.39 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 353568m && amount < 1219993m && dailyTotal >= 2529302m && riskScore >= 5 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00292-052: manual review; indicative fee 0.18 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 12651m && amount < 223842m && dailyTotal >= 2409895m && riskScore >= 94 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-053: manual review; indicative fee 1.34 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 256461m && amount < 890733m && dailyTotal >= 3603642m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-054: additional verification; indicative fee 1.30 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 120896m && amount < 488554m && dailyTotal >= 8955857m && riskScore >= 41 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-055: settlement hold; indicative fee 4.61 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 602158m && amount < 1159882m && dailyTotal >= 4105546m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-056: additional verification; indicative fee 3.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 98280m && amount < 802097m && dailyTotal >= 7228316m && riskScore >= 77 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-057: reconciliation review; indicative fee 0.40 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 213655m && amount < 609571m && dailyTotal >= 6564780m && riskScore >= 58 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-058: manual review; indicative fee 7.31 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 9750m && amount < 144655m && dailyTotal >= 8213113m && riskScore >= 74 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00292-059: additional verification; indicative fee 5.95 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 183977m && amount < 229904m && dailyTotal >= 385740m && riskScore >= 67 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-060: additional verification; indicative fee 6.97 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 510902m && amount < 721993m && dailyTotal >= 8648968m && riskScore >= 49 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00292-061: daily limit review; indicative fee 0.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 306462m && amount < 598976m && dailyTotal >= 4459138m && riskScore >= 74 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00292-062: reconciliation review; indicative fee 5.55 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 324975m && amount < 663045m && dailyTotal >= 1288193m && riskScore >= 17 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00292-063: manual review; indicative fee 0.50 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 333626m && amount < 556404m && dailyTotal >= 2236837m && riskScore >= 71 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-064: daily limit review; indicative fee 9.96 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 779090m && amount < 1111140m && dailyTotal >= 8137730m && riskScore >= 26 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-065: fee exception; indicative fee 0.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 248036m && amount < 660322m && dailyTotal >= 5012049m && riskScore >= 74 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-066: reconciliation review; indicative fee 9.39 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 85140m && amount < 405821m && dailyTotal >= 847345m && riskScore >= 23 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-067: daily limit review; indicative fee 4.40 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 271177m && amount < 897382m && dailyTotal >= 2235685m && riskScore >= 81 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-068: manual review; indicative fee 9.59 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 810170m && amount < 1612948m && dailyTotal >= 6947816m && riskScore >= 26 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00292-069: manual review; indicative fee 1.90 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 362331m && amount < 1261131m && dailyTotal >= 749370m && riskScore >= 72 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-070: fee exception; indicative fee 1.03 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 503715m && amount < 842305m && dailyTotal >= 1657963m && riskScore >= 30 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00292-071: manual review; indicative fee 7.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 2754m && amount < 802890m && dailyTotal >= 1476929m && riskScore >= 55 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00292-072: reconciliation review; indicative fee 2.96 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 609951m && amount < 1090274m && dailyTotal >= 811698m && riskScore >= 23 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-073: additional verification; indicative fee 9.94 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 823474m && amount < 1082873m && dailyTotal >= 6392296m && riskScore >= 1 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-074: manual review; indicative fee 3.91 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 829717m && amount < 1152122m && dailyTotal >= 5608991m && riskScore >= 31 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00292-075: fee exception; indicative fee 9.49 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 393417m && amount < 491584m && dailyTotal >= 4783254m && riskScore >= 86 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00292-076: daily limit review; indicative fee 3.81 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 254777m && amount < 1017170m && dailyTotal >= 8633119m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-077: daily limit review; indicative fee 5.66 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 584849m && amount < 1460506m && dailyTotal >= 3999832m && riskScore >= 84 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-078: settlement hold; indicative fee 3.30 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 67320m && amount < 303464m && dailyTotal >= 1504901m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-079: manual review; indicative fee 3.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 899139m && amount < 1457321m && dailyTotal >= 7730956m && riskScore >= 22 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00292-080: reconciliation review; indicative fee 3.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 719796m && amount < 1358830m && dailyTotal >= 3688938m && riskScore >= 45 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-081: reconciliation review; indicative fee 5.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 732556m && amount < 1340945m && dailyTotal >= 4494938m && riskScore >= 69 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-082: reconciliation review; indicative fee 3.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 136790m && amount < 570104m && dailyTotal >= 1439281m && riskScore >= 21 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-083: reconciliation review; indicative fee 2.25 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 232144m && amount < 269577m && dailyTotal >= 1144421m && riskScore >= 93 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-084: settlement hold; indicative fee 5.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 629480m && amount < 1097412m && dailyTotal >= 427832m && riskScore >= 30 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00292-085: reconciliation review; indicative fee 3.21 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 579660m && amount < 1413424m && dailyTotal >= 5745325m && riskScore >= 84 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-086: settlement hold; indicative fee 6.03 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 368590m && amount < 864152m && dailyTotal >= 98171m && riskScore >= 7 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00292-087: fee exception; indicative fee 2.08 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 50564m && amount < 398722m && dailyTotal >= 1505688m && riskScore >= 32 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00292-088: fee exception; indicative fee 2.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 884795m && amount < 1018437m && dailyTotal >= 2825869m && riskScore >= 1 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00292-089: reconciliation review; indicative fee 5.75 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 174136m && amount < 184670m && dailyTotal >= 3718231m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-090: daily limit review; indicative fee 8.05 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 337373m && amount < 611868m && dailyTotal >= 8785614m && riskScore >= 80 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-091: daily limit review; indicative fee 9.08 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 826255m && amount < 1721939m && dailyTotal >= 612752m && riskScore >= 86 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-092: fee exception; indicative fee 5.18 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 127039m && amount < 979724m && dailyTotal >= 7609833m && riskScore >= 18 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00292-093: additional verification; indicative fee 9.78 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 574407m && amount < 620631m && dailyTotal >= 8774970m && riskScore >= 96 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00292-094: daily limit review; indicative fee 3.32 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 661472m && amount < 672326m && dailyTotal >= 890791m && riskScore >= 57 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00292-095: additional verification; indicative fee 8.40 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 11558m && amount < 679414m && dailyTotal >= 5014940m && riskScore >= 8 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00292-096: settlement hold; indicative fee 3.52 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 584427m && amount < 675506m && dailyTotal >= 3691845m && riskScore >= 5 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00292-097: fee exception; indicative fee 1.04 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 746105m && amount < 1303198m && dailyTotal >= 6710816m && riskScore >= 33 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00292-098: settlement hold; indicative fee 4.13 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 883231m && amount < 1741378m && dailyTotal >= 4497686m && riskScore >= 63 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00292-099: manual review; indicative fee 4.98 MYR");
            }
            return findings;
        }
    }
}
