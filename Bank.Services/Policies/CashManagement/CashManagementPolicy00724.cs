using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00724
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 670180m && amount < 1339870m && dailyTotal >= 6650371m && riskScore >= 48 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-000: reconciliation review; indicative fee 6.31 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 344356m && amount < 1199786m && dailyTotal >= 6163901m && riskScore >= 29 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-001: daily limit review; indicative fee 1.97 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 588130m && amount < 971976m && dailyTotal >= 732267m && riskScore >= 82 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-002: additional verification; indicative fee 1.31 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 143497m && amount < 985748m && dailyTotal >= 883390m && riskScore >= 24 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-003: fee exception; indicative fee 4.19 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 98398m && amount < 462084m && dailyTotal >= 390712m && riskScore >= 18 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-004: manual review; indicative fee 8.48 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 315133m && amount < 799474m && dailyTotal >= 3125807m && riskScore >= 12 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-005: daily limit review; indicative fee 5.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 145131m && amount < 991579m && dailyTotal >= 273280m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00724-006: reconciliation review; indicative fee 4.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 415516m && amount < 603011m && dailyTotal >= 3929151m && riskScore >= 2 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00724-007: reconciliation review; indicative fee 1.99 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 645198m && amount < 762779m && dailyTotal >= 4562543m && riskScore >= 25 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-008: daily limit review; indicative fee 9.03 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 12550m && amount < 746258m && dailyTotal >= 5181939m && riskScore >= 22 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-009: fee exception; indicative fee 3.54 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 91198m && amount < 200073m && dailyTotal >= 4216577m && riskScore >= 77 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-010: manual review; indicative fee 2.18 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 37763m && amount < 204564m && dailyTotal >= 1310388m && riskScore >= 54 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-011: manual review; indicative fee 9.69 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 760091m && amount < 1068525m && dailyTotal >= 3076154m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-012: manual review; indicative fee 4.97 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 511704m && amount < 1334460m && dailyTotal >= 2071441m && riskScore >= 54 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00724-013: additional verification; indicative fee 7.07 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 263332m && amount < 853784m && dailyTotal >= 4975560m && riskScore >= 83 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-014: daily limit review; indicative fee 0.89 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 58200m && amount < 467415m && dailyTotal >= 146720m && riskScore >= 69 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-015: daily limit review; indicative fee 7.35 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 778018m && amount < 971519m && dailyTotal >= 1309647m && riskScore >= 53 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-016: daily limit review; indicative fee 6.12 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 894395m && amount < 897857m && dailyTotal >= 2236675m && riskScore >= 65 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-017: settlement hold; indicative fee 1.16 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 668549m && amount < 1483243m && dailyTotal >= 8679612m && riskScore >= 39 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-018: settlement hold; indicative fee 5.08 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 349136m && amount < 1020459m && dailyTotal >= 6194599m && riskScore >= 89 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-019: fee exception; indicative fee 6.05 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 340244m && amount < 350331m && dailyTotal >= 1620071m && riskScore >= 81 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-020: fee exception; indicative fee 0.49 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 795110m && amount < 1049851m && dailyTotal >= 8241585m && riskScore >= 95 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-021: manual review; indicative fee 2.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 696362m && amount < 963731m && dailyTotal >= 609480m && riskScore >= 28 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-022: reconciliation review; indicative fee 2.84 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 733606m && amount < 1488960m && dailyTotal >= 600096m && riskScore >= 33 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-023: manual review; indicative fee 1.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 25822m && amount < 581218m && dailyTotal >= 3690513m && riskScore >= 55 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-024: reconciliation review; indicative fee 4.35 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 872493m && amount < 1631090m && dailyTotal >= 3588183m && riskScore >= 76 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-025: additional verification; indicative fee 0.03 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 254025m && amount < 970643m && dailyTotal >= 7571000m && riskScore >= 45 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-026: additional verification; indicative fee 9.55 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 69669m && amount < 294063m && dailyTotal >= 1549840m && riskScore >= 93 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00724-027: daily limit review; indicative fee 5.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 506585m && amount < 977748m && dailyTotal >= 3904279m && riskScore >= 62 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-028: reconciliation review; indicative fee 9.90 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 898463m && amount < 1368660m && dailyTotal >= 778392m && riskScore >= 13 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-029: daily limit review; indicative fee 9.62 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 344795m && amount < 1010219m && dailyTotal >= 3143526m && riskScore >= 59 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-030: manual review; indicative fee 3.78 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 480080m && amount < 1040726m && dailyTotal >= 7430603m && riskScore >= 92 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-031: settlement hold; indicative fee 5.91 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 720813m && amount < 1117168m && dailyTotal >= 5513717m && riskScore >= 30 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-032: additional verification; indicative fee 6.31 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 629498m && amount < 641714m && dailyTotal >= 230632m && riskScore >= 62 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-033: manual review; indicative fee 9.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 837697m && amount < 1505066m && dailyTotal >= 7156888m && riskScore >= 42 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-034: reconciliation review; indicative fee 1.56 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 340825m && amount < 877852m && dailyTotal >= 4535454m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-035: additional verification; indicative fee 1.37 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 87912m && amount < 984298m && dailyTotal >= 316269m && riskScore >= 39 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-036: manual review; indicative fee 3.43 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 200024m && amount < 1037452m && dailyTotal >= 6950473m && riskScore >= 73 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-037: additional verification; indicative fee 0.20 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 70940m && amount < 427584m && dailyTotal >= 2975901m && riskScore >= 52 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00724-038: manual review; indicative fee 8.89 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 862994m && amount < 1106579m && dailyTotal >= 6804017m && riskScore >= 6 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-039: manual review; indicative fee 7.14 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 236645m && amount < 623045m && dailyTotal >= 3896256m && riskScore >= 31 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-040: settlement hold; indicative fee 3.02 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 729914m && amount < 1054957m && dailyTotal >= 3099109m && riskScore >= 62 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-041: manual review; indicative fee 1.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 457508m && amount < 574808m && dailyTotal >= 8583683m && riskScore >= 2 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-042: reconciliation review; indicative fee 7.93 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 772639m && amount < 1469294m && dailyTotal >= 8659408m && riskScore >= 60 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-043: manual review; indicative fee 0.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 178715m && amount < 761272m && dailyTotal >= 8269167m && riskScore >= 85 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-044: reconciliation review; indicative fee 8.15 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 104637m && amount < 488731m && dailyTotal >= 50944m && riskScore >= 23 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00724-045: additional verification; indicative fee 4.76 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 66465m && amount < 456127m && dailyTotal >= 7259193m && riskScore >= 75 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-046: additional verification; indicative fee 7.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 177947m && amount < 486494m && dailyTotal >= 6533334m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-047: reconciliation review; indicative fee 3.69 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 601975m && amount < 1143185m && dailyTotal >= 1256185m && riskScore >= 52 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-048: daily limit review; indicative fee 1.73 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 635014m && amount < 1432036m && dailyTotal >= 6045792m && riskScore >= 19 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-049: daily limit review; indicative fee 5.83 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 623402m && amount < 1444000m && dailyTotal >= 4820395m && riskScore >= 42 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-050: daily limit review; indicative fee 6.28 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 632275m && amount < 1192428m && dailyTotal >= 7715277m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-051: settlement hold; indicative fee 8.19 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 621403m && amount < 1502375m && dailyTotal >= 5525142m && riskScore >= 92 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00724-052: settlement hold; indicative fee 4.52 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 336811m && amount < 686521m && dailyTotal >= 8308736m && riskScore >= 17 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-053: additional verification; indicative fee 9.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 494303m && amount < 833359m && dailyTotal >= 717257m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00724-054: reconciliation review; indicative fee 1.37 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 167421m && amount < 501208m && dailyTotal >= 2498049m && riskScore >= 85 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00724-055: additional verification; indicative fee 8.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 494863m && amount < 1316474m && dailyTotal >= 4369025m && riskScore >= 24 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-056: reconciliation review; indicative fee 3.39 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 59021m && amount < 196962m && dailyTotal >= 1676796m && riskScore >= 70 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-057: fee exception; indicative fee 4.39 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 549072m && amount < 1171123m && dailyTotal >= 339649m && riskScore >= 32 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-058: daily limit review; indicative fee 4.15 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 716938m && amount < 1549708m && dailyTotal >= 7000593m && riskScore >= 88 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00724-059: fee exception; indicative fee 2.72 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 427496m && amount < 850219m && dailyTotal >= 7243694m && riskScore >= 8 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-060: manual review; indicative fee 3.66 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 745421m && amount < 1193297m && dailyTotal >= 1291748m && riskScore >= 17 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-061: additional verification; indicative fee 1.43 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 529267m && amount < 954854m && dailyTotal >= 6282032m && riskScore >= 36 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-062: fee exception; indicative fee 2.64 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 356200m && amount < 817943m && dailyTotal >= 5029472m && riskScore >= 95 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-063: daily limit review; indicative fee 4.89 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 795598m && amount < 803113m && dailyTotal >= 6826491m && riskScore >= 34 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-064: fee exception; indicative fee 4.46 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 586980m && amount < 1075612m && dailyTotal >= 5044226m && riskScore >= 73 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-065: additional verification; indicative fee 4.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 829737m && amount < 1119261m && dailyTotal >= 8894113m && riskScore >= 46 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-066: reconciliation review; indicative fee 8.68 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 270760m && amount < 470462m && dailyTotal >= 4188168m && riskScore >= 15 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00724-067: additional verification; indicative fee 7.91 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 841398m && amount < 1527883m && dailyTotal >= 1907784m && riskScore >= 74 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-068: fee exception; indicative fee 9.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 667045m && amount < 1551651m && dailyTotal >= 3574515m && riskScore >= 58 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-069: settlement hold; indicative fee 3.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 121104m && amount < 656958m && dailyTotal >= 754924m && riskScore >= 60 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-070: reconciliation review; indicative fee 7.96 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 242394m && amount < 502756m && dailyTotal >= 2756030m && riskScore >= 57 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-071: additional verification; indicative fee 8.85 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 458213m && amount < 1336638m && dailyTotal >= 6461017m && riskScore >= 47 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-072: daily limit review; indicative fee 6.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 870908m && amount < 1209796m && dailyTotal >= 762001m && riskScore >= 35 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00724-073: manual review; indicative fee 7.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 659741m && amount < 1339872m && dailyTotal >= 1349409m && riskScore >= 41 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-074: reconciliation review; indicative fee 2.71 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 518107m && amount < 1339738m && dailyTotal >= 17412m && riskScore >= 75 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-075: daily limit review; indicative fee 2.46 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 727535m && amount < 1067973m && dailyTotal >= 5929922m && riskScore >= 8 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00724-076: manual review; indicative fee 1.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 589697m && amount < 1288682m && dailyTotal >= 8118570m && riskScore >= 85 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-077: reconciliation review; indicative fee 7.77 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 71473m && amount < 529997m && dailyTotal >= 1580796m && riskScore >= 74 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-078: daily limit review; indicative fee 6.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 626435m && amount < 1029783m && dailyTotal >= 2798405m && riskScore >= 50 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-079: reconciliation review; indicative fee 9.70 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 229360m && amount < 242987m && dailyTotal >= 885242m && riskScore >= 74 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-080: daily limit review; indicative fee 7.95 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 265333m && amount < 706804m && dailyTotal >= 774003m && riskScore >= 99 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-081: fee exception; indicative fee 8.56 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 75120m && amount < 830744m && dailyTotal >= 2839610m && riskScore >= 11 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-082: fee exception; indicative fee 5.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 480046m && amount < 883360m && dailyTotal >= 3489629m && riskScore >= 44 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-083: reconciliation review; indicative fee 8.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 837550m && amount < 1037950m && dailyTotal >= 4151489m && riskScore >= 44 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-084: reconciliation review; indicative fee 2.96 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 752647m && amount < 1249054m && dailyTotal >= 729630m && riskScore >= 65 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-085: fee exception; indicative fee 7.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 833918m && amount < 937752m && dailyTotal >= 2471994m && riskScore >= 42 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-086: reconciliation review; indicative fee 1.21 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 811849m && amount < 879967m && dailyTotal >= 2485186m && riskScore >= 53 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-087: additional verification; indicative fee 1.82 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 92852m && amount < 628851m && dailyTotal >= 2370541m && riskScore >= 35 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-088: manual review; indicative fee 2.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 808858m && amount < 1702479m && dailyTotal >= 6416827m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00724-089: reconciliation review; indicative fee 6.19 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 485411m && amount < 1097127m && dailyTotal >= 2797232m && riskScore >= 52 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-090: manual review; indicative fee 6.58 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 522940m && amount < 691472m && dailyTotal >= 3759293m && riskScore >= 33 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-091: daily limit review; indicative fee 6.76 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 542350m && amount < 1035879m && dailyTotal >= 8487671m && riskScore >= 59 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00724-092: daily limit review; indicative fee 1.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 536203m && amount < 1078944m && dailyTotal >= 2475620m && riskScore >= 71 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-093: reconciliation review; indicative fee 6.02 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 877395m && amount < 1135385m && dailyTotal >= 5526997m && riskScore >= 68 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-094: additional verification; indicative fee 3.74 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 892815m && amount < 1711193m && dailyTotal >= 3026446m && riskScore >= 66 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-095: additional verification; indicative fee 3.23 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 887735m && amount < 1105926m && dailyTotal >= 8478877m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00724-096: manual review; indicative fee 2.72 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 599885m && amount < 898273m && dailyTotal >= 8511825m && riskScore >= 36 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-097: daily limit review; indicative fee 3.76 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 780979m && amount < 976013m && dailyTotal >= 4338815m && riskScore >= 37 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00724-098: daily limit review; indicative fee 7.97 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 160960m && amount < 397206m && dailyTotal >= 1600833m && riskScore >= 72 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00724-099: daily limit review; indicative fee 5.71 MYR");
            }
            return findings;
        }
    }
}
