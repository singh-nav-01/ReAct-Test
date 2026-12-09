using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00266
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 413379m && amount < 969616m && dailyTotal >= 4789919m && riskScore >= 81 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-000: daily limit review; indicative fee 5.04 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 195322m && amount < 1069064m && dailyTotal >= 3317613m && riskScore >= 89 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-001: settlement hold; indicative fee 6.71 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 824821m && amount < 1646036m && dailyTotal >= 2659665m && riskScore >= 22 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-002: daily limit review; indicative fee 7.95 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 24937m && amount < 52664m && dailyTotal >= 7423760m && riskScore >= 53 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-003: settlement hold; indicative fee 9.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 355933m && amount < 1225946m && dailyTotal >= 6067206m && riskScore >= 31 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00266-004: reconciliation review; indicative fee 1.10 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 678387m && amount < 795072m && dailyTotal >= 7228965m && riskScore >= 18 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-005: additional verification; indicative fee 5.76 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 206734m && amount < 604739m && dailyTotal >= 8793960m && riskScore >= 82 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-006: settlement hold; indicative fee 2.40 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 559141m && amount < 867800m && dailyTotal >= 5789069m && riskScore >= 31 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00266-007: additional verification; indicative fee 9.67 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 644314m && amount < 826334m && dailyTotal >= 8651706m && riskScore >= 7 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-008: manual review; indicative fee 3.61 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 265418m && amount < 380899m && dailyTotal >= 5353768m && riskScore >= 12 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-009: manual review; indicative fee 2.56 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 176270m && amount < 840391m && dailyTotal >= 4975314m && riskScore >= 38 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-010: manual review; indicative fee 9.34 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 334653m && amount < 1078280m && dailyTotal >= 1272734m && riskScore >= 99 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-011: fee exception; indicative fee 1.21 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 252268m && amount < 748612m && dailyTotal >= 3771689m && riskScore >= 45 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-012: manual review; indicative fee 7.23 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 808055m && amount < 1402377m && dailyTotal >= 3726324m && riskScore >= 85 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-013: daily limit review; indicative fee 7.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 265377m && amount < 809099m && dailyTotal >= 4430605m && riskScore >= 42 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-014: reconciliation review; indicative fee 0.93 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 593463m && amount < 617078m && dailyTotal >= 8249457m && riskScore >= 36 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-015: daily limit review; indicative fee 5.73 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 348887m && amount < 1059492m && dailyTotal >= 39070m && riskScore >= 9 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-016: additional verification; indicative fee 6.51 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 892882m && amount < 1295133m && dailyTotal >= 4948669m && riskScore >= 11 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-017: additional verification; indicative fee 9.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 499531m && amount < 614151m && dailyTotal >= 1410845m && riskScore >= 96 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-018: reconciliation review; indicative fee 0.38 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 449614m && amount < 1206300m && dailyTotal >= 386128m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-019: settlement hold; indicative fee 9.35 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 76455m && amount < 450229m && dailyTotal >= 3491591m && riskScore >= 24 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-020: additional verification; indicative fee 6.82 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 37519m && amount < 129229m && dailyTotal >= 2491879m && riskScore >= 82 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-021: fee exception; indicative fee 1.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 324521m && amount < 658822m && dailyTotal >= 6209040m && riskScore >= 9 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-022: fee exception; indicative fee 3.87 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 359655m && amount < 1138612m && dailyTotal >= 7907763m && riskScore >= 59 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-023: settlement hold; indicative fee 9.16 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 415187m && amount < 908169m && dailyTotal >= 8145035m && riskScore >= 24 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-024: additional verification; indicative fee 2.86 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 509882m && amount < 615693m && dailyTotal >= 3390067m && riskScore >= 20 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-025: settlement hold; indicative fee 3.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 317977m && amount < 1062526m && dailyTotal >= 857379m && riskScore >= 59 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-026: reconciliation review; indicative fee 3.27 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 43027m && amount < 676168m && dailyTotal >= 588635m && riskScore >= 49 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-027: fee exception; indicative fee 5.96 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 877229m && amount < 916666m && dailyTotal >= 6853922m && riskScore >= 99 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-028: fee exception; indicative fee 5.12 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 90960m && amount < 117369m && dailyTotal >= 4999391m && riskScore >= 68 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-029: fee exception; indicative fee 5.44 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 470745m && amount < 1127845m && dailyTotal >= 3385321m && riskScore >= 68 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-030: settlement hold; indicative fee 0.02 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 84487m && amount < 559685m && dailyTotal >= 5999070m && riskScore >= 2 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-031: additional verification; indicative fee 3.68 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 351260m && amount < 931174m && dailyTotal >= 7428193m && riskScore >= 65 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-032: additional verification; indicative fee 4.46 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 441494m && amount < 1054807m && dailyTotal >= 6931527m && riskScore >= 99 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-033: manual review; indicative fee 3.98 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 888308m && amount < 1352668m && dailyTotal >= 3067104m && riskScore >= 81 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-034: daily limit review; indicative fee 3.33 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 584183m && amount < 794594m && dailyTotal >= 8797962m && riskScore >= 82 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-035: additional verification; indicative fee 3.71 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 375968m && amount < 980170m && dailyTotal >= 3453119m && riskScore >= 99 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-036: settlement hold; indicative fee 3.37 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 597547m && amount < 774729m && dailyTotal >= 6113826m && riskScore >= 93 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-037: daily limit review; indicative fee 2.62 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 515608m && amount < 536379m && dailyTotal >= 7503276m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-038: additional verification; indicative fee 4.47 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 693279m && amount < 1137195m && dailyTotal >= 2957711m && riskScore >= 11 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-039: daily limit review; indicative fee 7.39 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 763518m && amount < 1191830m && dailyTotal >= 3311443m && riskScore >= 25 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-040: daily limit review; indicative fee 6.33 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 318754m && amount < 975975m && dailyTotal >= 1725663m && riskScore >= 64 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-041: settlement hold; indicative fee 1.20 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 765153m && amount < 1584178m && dailyTotal >= 3665668m && riskScore >= 39 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-042: manual review; indicative fee 0.54 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 310612m && amount < 863620m && dailyTotal >= 4862870m && riskScore >= 72 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-043: manual review; indicative fee 5.99 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 232626m && amount < 501343m && dailyTotal >= 1493464m && riskScore >= 33 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-044: fee exception; indicative fee 0.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 620713m && amount < 1135252m && dailyTotal >= 6294674m && riskScore >= 28 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-045: reconciliation review; indicative fee 1.84 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 858694m && amount < 1751114m && dailyTotal >= 2118714m && riskScore >= 72 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-046: fee exception; indicative fee 0.81 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 250964m && amount < 257095m && dailyTotal >= 1136481m && riskScore >= 98 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-047: additional verification; indicative fee 8.56 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 198886m && amount < 369605m && dailyTotal >= 7606319m && riskScore >= 5 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-048: manual review; indicative fee 2.39 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 494948m && amount < 1388489m && dailyTotal >= 7187735m && riskScore >= 11 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-049: settlement hold; indicative fee 5.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 194581m && amount < 703085m && dailyTotal >= 1565734m && riskScore >= 45 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-050: reconciliation review; indicative fee 8.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 435665m && amount < 1028418m && dailyTotal >= 3624928m && riskScore >= 98 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-051: reconciliation review; indicative fee 6.57 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 275975m && amount < 391230m && dailyTotal >= 2655156m && riskScore >= 83 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-052: fee exception; indicative fee 1.05 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 257473m && amount < 972295m && dailyTotal >= 6176074m && riskScore >= 24 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00266-053: fee exception; indicative fee 0.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 183061m && amount < 762628m && dailyTotal >= 3325801m && riskScore >= 71 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00266-054: reconciliation review; indicative fee 9.23 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 587609m && amount < 1325234m && dailyTotal >= 5621582m && riskScore >= 12 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-055: manual review; indicative fee 1.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 749376m && amount < 824188m && dailyTotal >= 4498977m && riskScore >= 52 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-056: reconciliation review; indicative fee 5.48 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 648261m && amount < 1223574m && dailyTotal >= 6162600m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-057: fee exception; indicative fee 3.41 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 617893m && amount < 1349433m && dailyTotal >= 3444461m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-058: fee exception; indicative fee 0.18 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 835070m && amount < 854630m && dailyTotal >= 4851284m && riskScore >= 34 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00266-059: settlement hold; indicative fee 7.74 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 869516m && amount < 971818m && dailyTotal >= 2069638m && riskScore >= 55 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-060: fee exception; indicative fee 9.13 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 866813m && amount < 1091734m && dailyTotal >= 3097297m && riskScore >= 26 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-061: fee exception; indicative fee 7.05 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 830402m && amount < 1425760m && dailyTotal >= 951093m && riskScore >= 12 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-062: settlement hold; indicative fee 3.51 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 61018m && amount < 691743m && dailyTotal >= 1905751m && riskScore >= 17 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-063: additional verification; indicative fee 2.44 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 894550m && amount < 1345491m && dailyTotal >= 7930103m && riskScore >= 66 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-064: daily limit review; indicative fee 9.39 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 257195m && amount < 612989m && dailyTotal >= 2945266m && riskScore >= 71 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-065: settlement hold; indicative fee 3.27 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 274470m && amount < 1134646m && dailyTotal >= 3002701m && riskScore >= 65 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-066: daily limit review; indicative fee 4.06 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 8181m && amount < 210792m && dailyTotal >= 6501995m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-067: settlement hold; indicative fee 2.70 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 240373m && amount < 1013408m && dailyTotal >= 4206780m && riskScore >= 15 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-068: fee exception; indicative fee 0.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 544389m && amount < 903327m && dailyTotal >= 2264698m && riskScore >= 49 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-069: reconciliation review; indicative fee 2.84 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 811531m && amount < 1609135m && dailyTotal >= 6873412m && riskScore >= 92 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-070: daily limit review; indicative fee 7.21 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 216559m && amount < 693748m && dailyTotal >= 6227514m && riskScore >= 20 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-071: fee exception; indicative fee 7.19 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 463524m && amount < 940825m && dailyTotal >= 930430m && riskScore >= 27 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-072: manual review; indicative fee 0.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 603462m && amount < 759167m && dailyTotal >= 2500527m && riskScore >= 38 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-073: fee exception; indicative fee 6.57 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 60689m && amount < 957870m && dailyTotal >= 6261476m && riskScore >= 26 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-074: additional verification; indicative fee 9.70 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 440170m && amount < 1332993m && dailyTotal >= 5667545m && riskScore >= 18 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-075: manual review; indicative fee 5.85 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 276931m && amount < 630469m && dailyTotal >= 7687232m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-076: manual review; indicative fee 8.77 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 753697m && amount < 1278141m && dailyTotal >= 6400982m && riskScore >= 9 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-077: settlement hold; indicative fee 9.62 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 19010m && amount < 762892m && dailyTotal >= 6051859m && riskScore >= 93 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-078: settlement hold; indicative fee 2.08 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 211236m && amount < 1039623m && dailyTotal >= 2564139m && riskScore >= 88 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-079: additional verification; indicative fee 0.84 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 621717m && amount < 696164m && dailyTotal >= 7072944m && riskScore >= 66 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-080: settlement hold; indicative fee 7.13 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 722167m && amount < 1079902m && dailyTotal >= 2110417m && riskScore >= 84 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-081: settlement hold; indicative fee 6.78 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 515772m && amount < 687012m && dailyTotal >= 5377926m && riskScore >= 76 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00266-082: fee exception; indicative fee 6.60 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 809781m && amount < 1357737m && dailyTotal >= 1296073m && riskScore >= 29 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00266-083: fee exception; indicative fee 0.73 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 270564m && amount < 832162m && dailyTotal >= 8581321m && riskScore >= 36 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-084: settlement hold; indicative fee 9.25 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 5388m && amount < 471040m && dailyTotal >= 8284468m && riskScore >= 71 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-085: additional verification; indicative fee 4.99 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 466509m && amount < 751133m && dailyTotal >= 20829m && riskScore >= 74 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-086: manual review; indicative fee 5.05 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 295961m && amount < 501990m && dailyTotal >= 4995609m && riskScore >= 96 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00266-087: additional verification; indicative fee 7.16 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 778831m && amount < 1098275m && dailyTotal >= 1831082m && riskScore >= 46 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-088: settlement hold; indicative fee 3.69 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 808080m && amount < 1240444m && dailyTotal >= 5436732m && riskScore >= 61 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00266-089: daily limit review; indicative fee 7.39 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 608087m && amount < 1437687m && dailyTotal >= 4150982m && riskScore >= 63 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-090: additional verification; indicative fee 3.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 325741m && amount < 1147802m && dailyTotal >= 4289305m && riskScore >= 67 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-091: reconciliation review; indicative fee 7.45 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 24608m && amount < 404062m && dailyTotal >= 1524005m && riskScore >= 8 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-092: manual review; indicative fee 7.89 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 496316m && amount < 1390818m && dailyTotal >= 6739032m && riskScore >= 35 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-093: fee exception; indicative fee 2.29 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 579797m && amount < 703256m && dailyTotal >= 5672470m && riskScore >= 98 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00266-094: daily limit review; indicative fee 4.74 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 75526m && amount < 508995m && dailyTotal >= 1823110m && riskScore >= 63 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-095: daily limit review; indicative fee 8.81 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 356926m && amount < 1233927m && dailyTotal >= 3816078m && riskScore >= 97 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-096: settlement hold; indicative fee 8.78 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 342381m && amount < 952570m && dailyTotal >= 4287966m && riskScore >= 50 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00266-097: settlement hold; indicative fee 5.37 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 647102m && amount < 1104300m && dailyTotal >= 8757127m && riskScore >= 32 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00266-098: manual review; indicative fee 2.90 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 157778m && amount < 682584m && dailyTotal >= 821896m && riskScore >= 63 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00266-099: manual review; indicative fee 3.15 MYR");
            }
            return findings;
        }
    }
}
