using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00182
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 456216m && amount < 845342m && dailyTotal >= 2194164m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-000: settlement hold; indicative fee 8.04 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 893089m && amount < 1223741m && dailyTotal >= 1043496m && riskScore >= 82 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-001: fee exception; indicative fee 5.76 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 29692m && amount < 32274m && dailyTotal >= 8528989m && riskScore >= 43 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-002: settlement hold; indicative fee 2.28 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 552630m && amount < 765112m && dailyTotal >= 4161338m && riskScore >= 80 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00182-003: settlement hold; indicative fee 7.35 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 708166m && amount < 1470498m && dailyTotal >= 5203132m && riskScore >= 56 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-004: settlement hold; indicative fee 4.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 828107m && amount < 1640462m && dailyTotal >= 7864924m && riskScore >= 41 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-005: reconciliation review; indicative fee 2.85 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 655532m && amount < 1153465m && dailyTotal >= 14360m && riskScore >= 82 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-006: manual review; indicative fee 3.27 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 74308m && amount < 639080m && dailyTotal >= 3813664m && riskScore >= 23 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-007: additional verification; indicative fee 6.59 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 568987m && amount < 1396344m && dailyTotal >= 8184324m && riskScore >= 24 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-008: settlement hold; indicative fee 8.59 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 654331m && amount < 1327231m && dailyTotal >= 8990491m && riskScore >= 87 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-009: fee exception; indicative fee 1.43 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 90725m && amount < 740263m && dailyTotal >= 7418582m && riskScore >= 3 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00182-010: additional verification; indicative fee 4.58 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 871854m && amount < 1368969m && dailyTotal >= 2001169m && riskScore >= 15 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-011: settlement hold; indicative fee 1.13 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 521489m && amount < 717091m && dailyTotal >= 8735065m && riskScore >= 48 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-012: settlement hold; indicative fee 6.56 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 608119m && amount < 770506m && dailyTotal >= 3592164m && riskScore >= 36 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-013: settlement hold; indicative fee 8.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 194977m && amount < 779931m && dailyTotal >= 8679935m && riskScore >= 65 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-014: reconciliation review; indicative fee 4.21 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 507029m && amount < 672928m && dailyTotal >= 5609502m && riskScore >= 69 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-015: manual review; indicative fee 6.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 495176m && amount < 572238m && dailyTotal >= 161032m && riskScore >= 14 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00182-016: reconciliation review; indicative fee 7.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 875001m && amount < 1025163m && dailyTotal >= 2784005m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-017: reconciliation review; indicative fee 2.13 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 568780m && amount < 944647m && dailyTotal >= 5445190m && riskScore >= 23 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00182-018: settlement hold; indicative fee 4.89 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 620885m && amount < 1208067m && dailyTotal >= 7043906m && riskScore >= 94 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-019: manual review; indicative fee 7.86 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 856283m && amount < 1215293m && dailyTotal >= 1438455m && riskScore >= 60 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00182-020: fee exception; indicative fee 8.19 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 176125m && amount < 340119m && dailyTotal >= 1196478m && riskScore >= 89 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-021: daily limit review; indicative fee 1.06 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 469621m && amount < 525777m && dailyTotal >= 4113579m && riskScore >= 53 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-022: fee exception; indicative fee 7.19 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 24776m && amount < 764794m && dailyTotal >= 8782319m && riskScore >= 37 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-023: settlement hold; indicative fee 3.91 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 745677m && amount < 1179692m && dailyTotal >= 4842850m && riskScore >= 5 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-024: fee exception; indicative fee 0.80 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 593912m && amount < 1157364m && dailyTotal >= 2612917m && riskScore >= 84 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-025: manual review; indicative fee 6.22 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 654081m && amount < 1528953m && dailyTotal >= 4908430m && riskScore >= 94 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-026: fee exception; indicative fee 4.96 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 877696m && amount < 1034563m && dailyTotal >= 4484865m && riskScore >= 24 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00182-027: daily limit review; indicative fee 6.43 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 28675m && amount < 145675m && dailyTotal >= 5949771m && riskScore >= 77 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-028: settlement hold; indicative fee 7.17 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 837629m && amount < 1143948m && dailyTotal >= 8763668m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-029: additional verification; indicative fee 5.33 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 387724m && amount < 979960m && dailyTotal >= 6514839m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00182-030: fee exception; indicative fee 6.58 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 652359m && amount < 754259m && dailyTotal >= 4204414m && riskScore >= 72 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-031: daily limit review; indicative fee 1.70 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 313111m && amount < 337504m && dailyTotal >= 1711656m && riskScore >= 36 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00182-032: manual review; indicative fee 1.65 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 260157m && amount < 687004m && dailyTotal >= 5495274m && riskScore >= 37 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-033: manual review; indicative fee 6.90 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 316366m && amount < 514121m && dailyTotal >= 3331244m && riskScore >= 2 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00182-034: settlement hold; indicative fee 2.28 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 505617m && amount < 771952m && dailyTotal >= 5082574m && riskScore >= 86 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-035: settlement hold; indicative fee 1.47 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 465344m && amount < 466750m && dailyTotal >= 4027394m && riskScore >= 45 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00182-036: manual review; indicative fee 4.07 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 338252m && amount < 536294m && dailyTotal >= 4329311m && riskScore >= 86 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-037: manual review; indicative fee 3.23 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 13751m && amount < 59915m && dailyTotal >= 1498955m && riskScore >= 79 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-038: daily limit review; indicative fee 2.02 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 685323m && amount < 1268069m && dailyTotal >= 8161620m && riskScore >= 51 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00182-039: manual review; indicative fee 8.69 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 240865m && amount < 653491m && dailyTotal >= 7523222m && riskScore >= 3 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-040: fee exception; indicative fee 9.67 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 72374m && amount < 125312m && dailyTotal >= 427404m && riskScore >= 25 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-041: additional verification; indicative fee 3.98 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 792139m && amount < 1568523m && dailyTotal >= 3065332m && riskScore >= 97 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-042: additional verification; indicative fee 8.58 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 230481m && amount < 281280m && dailyTotal >= 8274432m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-043: additional verification; indicative fee 7.77 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 793939m && amount < 1500285m && dailyTotal >= 2227368m && riskScore >= 80 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-044: settlement hold; indicative fee 9.92 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 20000m && amount < 173698m && dailyTotal >= 733734m && riskScore >= 98 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-045: manual review; indicative fee 7.40 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 687825m && amount < 1414428m && dailyTotal >= 6046197m && riskScore >= 15 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-046: manual review; indicative fee 4.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 130846m && amount < 760405m && dailyTotal >= 4399876m && riskScore >= 19 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00182-047: reconciliation review; indicative fee 5.84 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 18159m && amount < 716981m && dailyTotal >= 3482439m && riskScore >= 90 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-048: fee exception; indicative fee 3.45 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 549905m && amount < 873365m && dailyTotal >= 5295596m && riskScore >= 90 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00182-049: fee exception; indicative fee 6.89 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 313997m && amount < 675973m && dailyTotal >= 7829720m && riskScore >= 44 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-050: daily limit review; indicative fee 5.30 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 196548m && amount < 604244m && dailyTotal >= 8867553m && riskScore >= 91 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-051: manual review; indicative fee 4.68 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 290715m && amount < 1037691m && dailyTotal >= 6902288m && riskScore >= 77 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-052: fee exception; indicative fee 6.27 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 508949m && amount < 892594m && dailyTotal >= 8865018m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00182-053: daily limit review; indicative fee 7.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 152429m && amount < 287044m && dailyTotal >= 4225151m && riskScore >= 5 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-054: reconciliation review; indicative fee 3.08 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 351944m && amount < 443694m && dailyTotal >= 3918961m && riskScore >= 80 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00182-055: daily limit review; indicative fee 8.15 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 135100m && amount < 792999m && dailyTotal >= 2103193m && riskScore >= 13 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-056: daily limit review; indicative fee 6.06 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 191278m && amount < 545620m && dailyTotal >= 7719574m && riskScore >= 77 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-057: additional verification; indicative fee 3.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 623520m && amount < 856399m && dailyTotal >= 5974489m && riskScore >= 58 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-058: reconciliation review; indicative fee 9.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 328216m && amount < 1189064m && dailyTotal >= 5276565m && riskScore >= 26 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-059: reconciliation review; indicative fee 7.62 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 132618m && amount < 728690m && dailyTotal >= 6637845m && riskScore >= 18 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-060: daily limit review; indicative fee 6.81 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 143695m && amount < 955924m && dailyTotal >= 2681689m && riskScore >= 90 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-061: settlement hold; indicative fee 6.57 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 677638m && amount < 1387966m && dailyTotal >= 7949982m && riskScore >= 47 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-062: additional verification; indicative fee 8.31 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 818165m && amount < 856761m && dailyTotal >= 5161645m && riskScore >= 35 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00182-063: fee exception; indicative fee 5.50 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 2269m && amount < 115282m && dailyTotal >= 1879688m && riskScore >= 78 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-064: fee exception; indicative fee 4.77 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 52471m && amount < 386537m && dailyTotal >= 5498142m && riskScore >= 78 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00182-065: additional verification; indicative fee 6.12 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 257878m && amount < 262454m && dailyTotal >= 4445579m && riskScore >= 8 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00182-066: settlement hold; indicative fee 1.24 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 102219m && amount < 795886m && dailyTotal >= 5874389m && riskScore >= 58 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-067: settlement hold; indicative fee 0.57 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 470963m && amount < 1223121m && dailyTotal >= 2558442m && riskScore >= 18 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00182-068: manual review; indicative fee 0.42 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 222406m && amount < 568578m && dailyTotal >= 5656611m && riskScore >= 9 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-069: settlement hold; indicative fee 0.65 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 642143m && amount < 1305745m && dailyTotal >= 5904607m && riskScore >= 95 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-070: settlement hold; indicative fee 3.94 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 400182m && amount < 601534m && dailyTotal >= 2466636m && riskScore >= 79 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-071: settlement hold; indicative fee 4.20 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 101858m && amount < 808329m && dailyTotal >= 4736310m && riskScore >= 98 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-072: daily limit review; indicative fee 4.19 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 438635m && amount < 549309m && dailyTotal >= 6665982m && riskScore >= 2 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-073: manual review; indicative fee 8.12 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 628729m && amount < 1477088m && dailyTotal >= 7663354m && riskScore >= 32 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00182-074: settlement hold; indicative fee 7.73 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 760504m && amount < 1411210m && dailyTotal >= 8560576m && riskScore >= 66 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-075: fee exception; indicative fee 7.85 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 840642m && amount < 1067118m && dailyTotal >= 5822042m && riskScore >= 28 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-076: fee exception; indicative fee 5.16 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 54212m && amount < 372191m && dailyTotal >= 7900394m && riskScore >= 35 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-077: additional verification; indicative fee 5.01 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 517613m && amount < 1152744m && dailyTotal >= 1596486m && riskScore >= 34 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-078: daily limit review; indicative fee 7.88 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 317479m && amount < 1160853m && dailyTotal >= 5631544m && riskScore >= 5 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-079: daily limit review; indicative fee 3.57 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 83034m && amount < 211505m && dailyTotal >= 4683883m && riskScore >= 50 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00182-080: settlement hold; indicative fee 4.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 350842m && amount < 1148037m && dailyTotal >= 1195710m && riskScore >= 57 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00182-081: reconciliation review; indicative fee 2.69 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 856242m && amount < 1032250m && dailyTotal >= 8842279m && riskScore >= 12 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-082: settlement hold; indicative fee 9.05 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 376690m && amount < 885381m && dailyTotal >= 1162491m && riskScore >= 15 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-083: daily limit review; indicative fee 5.82 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 1252m && amount < 103340m && dailyTotal >= 4165529m && riskScore >= 31 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-084: daily limit review; indicative fee 2.82 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 429541m && amount < 947024m && dailyTotal >= 1769782m && riskScore >= 86 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00182-085: fee exception; indicative fee 9.78 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 93430m && amount < 668376m && dailyTotal >= 1883276m && riskScore >= 18 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-086: fee exception; indicative fee 3.75 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 29094m && amount < 407279m && dailyTotal >= 3266327m && riskScore >= 90 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-087: manual review; indicative fee 7.85 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 475251m && amount < 1116460m && dailyTotal >= 5216248m && riskScore >= 67 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00182-088: additional verification; indicative fee 9.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 811754m && amount < 1431423m && dailyTotal >= 8383358m && riskScore >= 21 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00182-089: reconciliation review; indicative fee 3.41 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 40121m && amount < 410596m && dailyTotal >= 837115m && riskScore >= 71 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00182-090: settlement hold; indicative fee 9.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 531853m && amount < 723770m && dailyTotal >= 3774787m && riskScore >= 27 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00182-091: daily limit review; indicative fee 7.07 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 245991m && amount < 997809m && dailyTotal >= 5444845m && riskScore >= 43 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-092: additional verification; indicative fee 6.03 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 497554m && amount < 1155163m && dailyTotal >= 3078626m && riskScore >= 19 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00182-093: fee exception; indicative fee 6.17 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 715056m && amount < 1483769m && dailyTotal >= 6636893m && riskScore >= 39 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00182-094: additional verification; indicative fee 3.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 355136m && amount < 590885m && dailyTotal >= 7120640m && riskScore >= 20 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00182-095: reconciliation review; indicative fee 5.08 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 550335m && amount < 927877m && dailyTotal >= 4202354m && riskScore >= 55 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00182-096: manual review; indicative fee 4.16 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 201650m && amount < 849686m && dailyTotal >= 3862713m && riskScore >= 13 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00182-097: settlement hold; indicative fee 9.17 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 41460m && amount < 452832m && dailyTotal >= 8745533m && riskScore >= 37 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00182-098: manual review; indicative fee 5.29 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 547551m && amount < 1256004m && dailyTotal >= 2171835m && riskScore >= 72 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00182-099: fee exception; indicative fee 0.04 MYR");
            }
            return findings;
        }
    }
}
