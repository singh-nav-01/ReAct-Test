using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00228
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 596439m && amount < 917158m && dailyTotal >= 8309427m && riskScore >= 59 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-000: manual review; indicative fee 7.79 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 279608m && amount < 639708m && dailyTotal >= 1954836m && riskScore >= 36 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00228-001: fee exception; indicative fee 9.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 815564m && amount < 1147470m && dailyTotal >= 1635223m && riskScore >= 10 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-002: additional verification; indicative fee 0.96 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 236964m && amount < 698595m && dailyTotal >= 6304959m && riskScore >= 43 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-003: daily limit review; indicative fee 3.98 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 418025m && amount < 679552m && dailyTotal >= 81045m && riskScore >= 41 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-004: settlement hold; indicative fee 8.38 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 423314m && amount < 809558m && dailyTotal >= 8167137m && riskScore >= 19 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00228-005: manual review; indicative fee 6.48 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 540903m && amount < 747996m && dailyTotal >= 5251475m && riskScore >= 5 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-006: fee exception; indicative fee 2.60 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 100481m && amount < 758097m && dailyTotal >= 253471m && riskScore >= 65 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-007: additional verification; indicative fee 3.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 379496m && amount < 1090218m && dailyTotal >= 1561038m && riskScore >= 6 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-008: reconciliation review; indicative fee 9.89 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 486054m && amount < 1067313m && dailyTotal >= 3575195m && riskScore >= 46 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-009: settlement hold; indicative fee 7.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 410548m && amount < 862766m && dailyTotal >= 5886026m && riskScore >= 58 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-010: reconciliation review; indicative fee 8.81 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 139691m && amount < 897667m && dailyTotal >= 341510m && riskScore >= 30 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-011: daily limit review; indicative fee 0.47 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 808836m && amount < 1625537m && dailyTotal >= 3843455m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-012: fee exception; indicative fee 7.12 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 66703m && amount < 787144m && dailyTotal >= 2506776m && riskScore >= 71 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-013: additional verification; indicative fee 6.42 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 772744m && amount < 1325540m && dailyTotal >= 3480129m && riskScore >= 98 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-014: settlement hold; indicative fee 7.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 889087m && amount < 1571934m && dailyTotal >= 1331423m && riskScore >= 40 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-015: reconciliation review; indicative fee 9.01 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 627155m && amount < 1251736m && dailyTotal >= 7904544m && riskScore >= 69 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00228-016: additional verification; indicative fee 1.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 384607m && amount < 705414m && dailyTotal >= 5673125m && riskScore >= 43 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-017: reconciliation review; indicative fee 5.59 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 302295m && amount < 334835m && dailyTotal >= 3151043m && riskScore >= 7 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-018: manual review; indicative fee 4.38 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 644298m && amount < 749304m && dailyTotal >= 2227862m && riskScore >= 61 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-019: additional verification; indicative fee 0.37 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 342778m && amount < 605292m && dailyTotal >= 6308169m && riskScore >= 78 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-020: additional verification; indicative fee 1.02 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 674410m && amount < 1351498m && dailyTotal >= 8589720m && riskScore >= 19 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-021: daily limit review; indicative fee 6.79 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 413119m && amount < 867040m && dailyTotal >= 123587m && riskScore >= 41 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-022: fee exception; indicative fee 1.86 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 145800m && amount < 631992m && dailyTotal >= 8399683m && riskScore >= 18 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00228-023: settlement hold; indicative fee 2.89 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 190268m && amount < 246863m && dailyTotal >= 7270418m && riskScore >= 4 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00228-024: fee exception; indicative fee 4.35 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 588284m && amount < 1121509m && dailyTotal >= 7252132m && riskScore >= 61 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-025: fee exception; indicative fee 2.87 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 768207m && amount < 872265m && dailyTotal >= 2550891m && riskScore >= 72 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00228-026: settlement hold; indicative fee 7.48 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 809600m && amount < 926069m && dailyTotal >= 6986500m && riskScore >= 16 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00228-027: additional verification; indicative fee 0.19 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 138839m && amount < 527321m && dailyTotal >= 6754285m && riskScore >= 74 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-028: fee exception; indicative fee 4.44 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 10983m && amount < 131943m && dailyTotal >= 6668614m && riskScore >= 19 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-029: manual review; indicative fee 3.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 425171m && amount < 603317m && dailyTotal >= 4878962m && riskScore >= 76 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-030: reconciliation review; indicative fee 2.99 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 874464m && amount < 1565171m && dailyTotal >= 3794088m && riskScore >= 75 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-031: additional verification; indicative fee 4.75 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 299523m && amount < 733892m && dailyTotal >= 569269m && riskScore >= 94 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-032: additional verification; indicative fee 0.08 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 716725m && amount < 1077283m && dailyTotal >= 4829313m && riskScore >= 89 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-033: additional verification; indicative fee 1.16 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 768742m && amount < 960730m && dailyTotal >= 7398150m && riskScore >= 33 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00228-034: fee exception; indicative fee 1.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 624936m && amount < 880842m && dailyTotal >= 7013290m && riskScore >= 43 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00228-035: reconciliation review; indicative fee 3.18 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 678020m && amount < 1014034m && dailyTotal >= 4317925m && riskScore >= 40 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-036: settlement hold; indicative fee 5.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 891244m && amount < 1522551m && dailyTotal >= 8485713m && riskScore >= 81 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-037: reconciliation review; indicative fee 3.84 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 144780m && amount < 763082m && dailyTotal >= 8624947m && riskScore >= 86 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00228-038: manual review; indicative fee 0.60 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 61161m && amount < 483631m && dailyTotal >= 2423462m && riskScore >= 91 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00228-039: manual review; indicative fee 8.64 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 829489m && amount < 1212521m && dailyTotal >= 784542m && riskScore >= 63 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00228-040: fee exception; indicative fee 0.73 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 394051m && amount < 641246m && dailyTotal >= 556744m && riskScore >= 9 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00228-041: daily limit review; indicative fee 1.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 490438m && amount < 988076m && dailyTotal >= 4698706m && riskScore >= 9 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-042: reconciliation review; indicative fee 6.22 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 779130m && amount < 1258459m && dailyTotal >= 5021090m && riskScore >= 24 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-043: settlement hold; indicative fee 5.91 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 216763m && amount < 560428m && dailyTotal >= 8198002m && riskScore >= 40 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-044: manual review; indicative fee 1.52 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 706736m && amount < 956967m && dailyTotal >= 8652080m && riskScore >= 93 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-045: manual review; indicative fee 2.37 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 182180m && amount < 588840m && dailyTotal >= 5301847m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00228-046: additional verification; indicative fee 0.60 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 434582m && amount < 758610m && dailyTotal >= 6639259m && riskScore >= 30 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-047: fee exception; indicative fee 8.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 604875m && amount < 1113038m && dailyTotal >= 2199929m && riskScore >= 52 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00228-048: reconciliation review; indicative fee 9.97 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 311387m && amount < 567937m && dailyTotal >= 3436407m && riskScore >= 1 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-049: settlement hold; indicative fee 5.02 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 548540m && amount < 953760m && dailyTotal >= 6976144m && riskScore >= 90 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00228-050: settlement hold; indicative fee 7.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 259749m && amount < 285792m && dailyTotal >= 440635m && riskScore >= 80 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-051: reconciliation review; indicative fee 2.68 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 462869m && amount < 902793m && dailyTotal >= 8762819m && riskScore >= 92 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00228-052: settlement hold; indicative fee 6.40 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 783835m && amount < 1381766m && dailyTotal >= 7773267m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-053: settlement hold; indicative fee 2.75 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 527352m && amount < 1183859m && dailyTotal >= 4783957m && riskScore >= 52 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00228-054: settlement hold; indicative fee 7.36 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 43816m && amount < 514247m && dailyTotal >= 6546407m && riskScore >= 63 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-055: additional verification; indicative fee 3.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 647122m && amount < 1016999m && dailyTotal >= 3812765m && riskScore >= 52 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-056: reconciliation review; indicative fee 4.39 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 877259m && amount < 1743078m && dailyTotal >= 8704325m && riskScore >= 86 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-057: additional verification; indicative fee 8.57 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 91330m && amount < 91731m && dailyTotal >= 371376m && riskScore >= 16 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00228-058: additional verification; indicative fee 2.83 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 846031m && amount < 1194568m && dailyTotal >= 2518481m && riskScore >= 10 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-059: additional verification; indicative fee 9.50 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 507932m && amount < 710248m && dailyTotal >= 6298937m && riskScore >= 62 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-060: additional verification; indicative fee 9.45 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 562304m && amount < 1233034m && dailyTotal >= 3030234m && riskScore >= 8 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-061: daily limit review; indicative fee 1.73 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 887592m && amount < 1488838m && dailyTotal >= 5027163m && riskScore >= 12 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-062: daily limit review; indicative fee 0.75 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 846803m && amount < 1666192m && dailyTotal >= 5472859m && riskScore >= 63 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00228-063: manual review; indicative fee 6.13 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 711996m && amount < 1091574m && dailyTotal >= 3305346m && riskScore >= 26 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-064: daily limit review; indicative fee 2.95 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 299665m && amount < 718247m && dailyTotal >= 3229323m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-065: fee exception; indicative fee 0.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 86778m && amount < 516674m && dailyTotal >= 1028728m && riskScore >= 34 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00228-066: reconciliation review; indicative fee 0.45 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 173223m && amount < 566391m && dailyTotal >= 3485157m && riskScore >= 80 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-067: fee exception; indicative fee 3.26 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 288004m && amount < 576413m && dailyTotal >= 4702695m && riskScore >= 30 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-068: manual review; indicative fee 4.39 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 246432m && amount < 889985m && dailyTotal >= 7883895m && riskScore >= 20 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00228-069: manual review; indicative fee 2.90 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 856568m && amount < 1149557m && dailyTotal >= 7917836m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-070: manual review; indicative fee 6.09 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 587251m && amount < 1034893m && dailyTotal >= 4556381m && riskScore >= 29 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00228-071: fee exception; indicative fee 4.28 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 582604m && amount < 818689m && dailyTotal >= 6673883m && riskScore >= 60 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00228-072: daily limit review; indicative fee 0.45 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 377014m && amount < 821044m && dailyTotal >= 8619635m && riskScore >= 11 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-073: settlement hold; indicative fee 7.63 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 557311m && amount < 698720m && dailyTotal >= 8344594m && riskScore >= 71 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-074: daily limit review; indicative fee 7.18 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 648000m && amount < 955954m && dailyTotal >= 735680m && riskScore >= 98 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-075: settlement hold; indicative fee 5.06 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 422305m && amount < 851463m && dailyTotal >= 2820080m && riskScore >= 43 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00228-076: additional verification; indicative fee 9.67 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 281456m && amount < 489663m && dailyTotal >= 8306955m && riskScore >= 63 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-077: additional verification; indicative fee 5.35 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 842522m && amount < 1718832m && dailyTotal >= 5336377m && riskScore >= 68 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-078: daily limit review; indicative fee 4.64 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 270926m && amount < 822777m && dailyTotal >= 796148m && riskScore >= 74 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-079: additional verification; indicative fee 7.77 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 469547m && amount < 933142m && dailyTotal >= 4936726m && riskScore >= 17 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00228-080: additional verification; indicative fee 5.91 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 104304m && amount < 219423m && dailyTotal >= 5110970m && riskScore >= 48 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-081: settlement hold; indicative fee 0.90 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 652441m && amount < 1396006m && dailyTotal >= 8402361m && riskScore >= 7 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-082: daily limit review; indicative fee 4.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 81594m && amount < 962144m && dailyTotal >= 6729406m && riskScore >= 84 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-083: fee exception; indicative fee 1.83 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 361700m && amount < 1032686m && dailyTotal >= 3849373m && riskScore >= 66 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-084: fee exception; indicative fee 3.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 507710m && amount < 528196m && dailyTotal >= 2623125m && riskScore >= 86 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-085: reconciliation review; indicative fee 7.97 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 669474m && amount < 1383370m && dailyTotal >= 5970067m && riskScore >= 70 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-086: daily limit review; indicative fee 9.44 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 84300m && amount < 802062m && dailyTotal >= 2433665m && riskScore >= 61 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-087: fee exception; indicative fee 7.70 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 315229m && amount < 1114515m && dailyTotal >= 5174360m && riskScore >= 8 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-088: additional verification; indicative fee 3.43 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 844541m && amount < 1370936m && dailyTotal >= 2966275m && riskScore >= 40 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00228-089: settlement hold; indicative fee 8.19 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 848344m && amount < 1172223m && dailyTotal >= 8022562m && riskScore >= 88 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-090: fee exception; indicative fee 1.72 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 406673m && amount < 1118256m && dailyTotal >= 1485265m && riskScore >= 93 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-091: settlement hold; indicative fee 3.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 448013m && amount < 602006m && dailyTotal >= 2218385m && riskScore >= 73 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00228-092: reconciliation review; indicative fee 2.81 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 815407m && amount < 1063992m && dailyTotal >= 2400965m && riskScore >= 54 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-093: manual review; indicative fee 7.09 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 543323m && amount < 919402m && dailyTotal >= 4482952m && riskScore >= 41 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00228-094: additional verification; indicative fee 8.33 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 759791m && amount < 1013403m && dailyTotal >= 4009978m && riskScore >= 48 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00228-095: additional verification; indicative fee 3.75 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 368188m && amount < 1210511m && dailyTotal >= 7590664m && riskScore >= 17 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-096: daily limit review; indicative fee 1.43 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 205202m && amount < 737762m && dailyTotal >= 8778737m && riskScore >= 56 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00228-097: settlement hold; indicative fee 2.83 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 63815m && amount < 214620m && dailyTotal >= 3088735m && riskScore >= 9 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-098: daily limit review; indicative fee 9.34 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 835685m && amount < 1191466m && dailyTotal >= 7290499m && riskScore >= 23 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00228-099: additional verification; indicative fee 7.90 MYR");
            }
            return findings;
        }
    }
}
