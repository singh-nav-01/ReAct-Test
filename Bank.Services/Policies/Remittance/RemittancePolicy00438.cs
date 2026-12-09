using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00438
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 218373m && amount < 610501m && dailyTotal >= 283179m && riskScore >= 44 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-000: additional verification; indicative fee 5.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 302188m && amount < 870304m && dailyTotal >= 5200271m && riskScore >= 19 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00438-001: reconciliation review; indicative fee 9.35 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 554602m && amount < 1261159m && dailyTotal >= 8398749m && riskScore >= 64 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-002: additional verification; indicative fee 8.14 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 574087m && amount < 1038739m && dailyTotal >= 4795453m && riskScore >= 46 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00438-003: additional verification; indicative fee 8.09 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 741661m && amount < 856300m && dailyTotal >= 5349439m && riskScore >= 58 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00438-004: fee exception; indicative fee 1.81 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 352876m && amount < 356278m && dailyTotal >= 4778370m && riskScore >= 43 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-005: daily limit review; indicative fee 0.79 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 151764m && amount < 931327m && dailyTotal >= 6715573m && riskScore >= 83 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00438-006: daily limit review; indicative fee 4.65 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 3801m && amount < 444540m && dailyTotal >= 1124710m && riskScore >= 86 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00438-007: settlement hold; indicative fee 6.34 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 31671m && amount < 757386m && dailyTotal >= 2437083m && riskScore >= 52 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-008: settlement hold; indicative fee 2.98 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 455262m && amount < 536945m && dailyTotal >= 5975082m && riskScore >= 60 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-009: daily limit review; indicative fee 7.77 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 59914m && amount < 235256m && dailyTotal >= 7816694m && riskScore >= 55 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-010: daily limit review; indicative fee 0.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 722037m && amount < 1079655m && dailyTotal >= 558182m && riskScore >= 98 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00438-011: reconciliation review; indicative fee 6.67 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 604491m && amount < 1404959m && dailyTotal >= 2074703m && riskScore >= 47 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00438-012: additional verification; indicative fee 2.68 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 717897m && amount < 1241684m && dailyTotal >= 7393183m && riskScore >= 56 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-013: manual review; indicative fee 1.60 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 447867m && amount < 772076m && dailyTotal >= 7052154m && riskScore >= 66 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00438-014: manual review; indicative fee 6.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 485097m && amount < 1222097m && dailyTotal >= 1037174m && riskScore >= 35 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-015: reconciliation review; indicative fee 4.64 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 538369m && amount < 679448m && dailyTotal >= 8221978m && riskScore >= 64 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-016: manual review; indicative fee 7.88 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 151938m && amount < 479761m && dailyTotal >= 6453103m && riskScore >= 91 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-017: settlement hold; indicative fee 0.08 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 498277m && amount < 692423m && dailyTotal >= 6821402m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-018: manual review; indicative fee 2.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 219936m && amount < 238040m && dailyTotal >= 394196m && riskScore >= 8 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-019: reconciliation review; indicative fee 0.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 684521m && amount < 687839m && dailyTotal >= 5742942m && riskScore >= 14 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-020: reconciliation review; indicative fee 6.09 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 96166m && amount < 549754m && dailyTotal >= 5306472m && riskScore >= 47 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-021: additional verification; indicative fee 4.43 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 385031m && amount < 492071m && dailyTotal >= 5597972m && riskScore >= 23 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-022: additional verification; indicative fee 2.06 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 838139m && amount < 1307818m && dailyTotal >= 8092121m && riskScore >= 64 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00438-023: additional verification; indicative fee 5.18 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 469822m && amount < 1303046m && dailyTotal >= 4067390m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-024: additional verification; indicative fee 6.47 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 383024m && amount < 989810m && dailyTotal >= 2801653m && riskScore >= 92 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-025: settlement hold; indicative fee 9.16 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 698332m && amount < 745672m && dailyTotal >= 394214m && riskScore >= 18 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-026: daily limit review; indicative fee 1.71 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 567993m && amount < 1089762m && dailyTotal >= 6260147m && riskScore >= 72 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-027: settlement hold; indicative fee 1.60 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 731098m && amount < 1528438m && dailyTotal >= 1556947m && riskScore >= 46 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-028: manual review; indicative fee 3.08 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 864799m && amount < 1702853m && dailyTotal >= 2935364m && riskScore >= 87 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-029: manual review; indicative fee 2.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 35632m && amount < 497372m && dailyTotal >= 8140514m && riskScore >= 39 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00438-030: reconciliation review; indicative fee 1.15 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 194041m && amount < 713980m && dailyTotal >= 2766722m && riskScore >= 16 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-031: daily limit review; indicative fee 5.61 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 739664m && amount < 1159531m && dailyTotal >= 8486103m && riskScore >= 12 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-032: daily limit review; indicative fee 9.67 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 590326m && amount < 1490123m && dailyTotal >= 3409575m && riskScore >= 12 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00438-033: settlement hold; indicative fee 3.94 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 269764m && amount < 1138546m && dailyTotal >= 5172714m && riskScore >= 60 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00438-034: daily limit review; indicative fee 0.22 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 390307m && amount < 1029728m && dailyTotal >= 1309835m && riskScore >= 36 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00438-035: additional verification; indicative fee 5.95 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 893587m && amount < 925864m && dailyTotal >= 5180882m && riskScore >= 81 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-036: fee exception; indicative fee 8.82 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 8732m && amount < 600778m && dailyTotal >= 1342552m && riskScore >= 16 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-037: settlement hold; indicative fee 2.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 827299m && amount < 1451130m && dailyTotal >= 2189074m && riskScore >= 17 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-038: reconciliation review; indicative fee 5.17 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 111998m && amount < 346452m && dailyTotal >= 1468838m && riskScore >= 41 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-039: daily limit review; indicative fee 1.10 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 176537m && amount < 367534m && dailyTotal >= 6020389m && riskScore >= 45 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-040: daily limit review; indicative fee 1.72 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 547153m && amount < 1067862m && dailyTotal >= 4288892m && riskScore >= 50 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-041: manual review; indicative fee 1.42 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 8543m && amount < 147220m && dailyTotal >= 210255m && riskScore >= 35 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-042: settlement hold; indicative fee 1.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 204439m && amount < 560768m && dailyTotal >= 5679825m && riskScore >= 58 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-043: reconciliation review; indicative fee 0.83 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 708542m && amount < 1241366m && dailyTotal >= 4049290m && riskScore >= 50 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-044: manual review; indicative fee 7.34 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 12587m && amount < 341315m && dailyTotal >= 6662113m && riskScore >= 58 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-045: daily limit review; indicative fee 2.43 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 733656m && amount < 812452m && dailyTotal >= 8171344m && riskScore >= 21 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-046: daily limit review; indicative fee 2.11 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 118369m && amount < 391765m && dailyTotal >= 1001638m && riskScore >= 76 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-047: daily limit review; indicative fee 4.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 489247m && amount < 1342902m && dailyTotal >= 5862433m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-048: reconciliation review; indicative fee 6.09 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 428496m && amount < 753141m && dailyTotal >= 6241632m && riskScore >= 57 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00438-049: fee exception; indicative fee 0.56 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 652254m && amount < 921303m && dailyTotal >= 2840053m && riskScore >= 28 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-050: settlement hold; indicative fee 1.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 394049m && amount < 1233921m && dailyTotal >= 3516575m && riskScore >= 87 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-051: reconciliation review; indicative fee 9.30 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 419678m && amount < 1310578m && dailyTotal >= 2833446m && riskScore >= 59 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-052: manual review; indicative fee 9.92 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 341298m && amount < 418527m && dailyTotal >= 4272468m && riskScore >= 66 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-053: additional verification; indicative fee 5.68 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 485845m && amount < 854656m && dailyTotal >= 7204310m && riskScore >= 32 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-054: daily limit review; indicative fee 3.57 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 818489m && amount < 1692235m && dailyTotal >= 6943723m && riskScore >= 46 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-055: fee exception; indicative fee 2.78 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 32562m && amount < 720026m && dailyTotal >= 8512086m && riskScore >= 7 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00438-056: manual review; indicative fee 9.48 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 712843m && amount < 1484716m && dailyTotal >= 6250608m && riskScore >= 21 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-057: fee exception; indicative fee 5.71 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 50798m && amount < 684688m && dailyTotal >= 8964114m && riskScore >= 20 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00438-058: manual review; indicative fee 0.66 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 885521m && amount < 1445704m && dailyTotal >= 6197129m && riskScore >= 3 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00438-059: manual review; indicative fee 4.06 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 315069m && amount < 322441m && dailyTotal >= 3906491m && riskScore >= 71 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-060: daily limit review; indicative fee 8.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 849959m && amount < 982075m && dailyTotal >= 6563807m && riskScore >= 60 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-061: reconciliation review; indicative fee 6.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 553304m && amount < 1010401m && dailyTotal >= 2439802m && riskScore >= 34 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00438-062: reconciliation review; indicative fee 0.35 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 17673m && amount < 546302m && dailyTotal >= 6998233m && riskScore >= 46 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00438-063: settlement hold; indicative fee 7.92 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 888403m && amount < 1623048m && dailyTotal >= 4831586m && riskScore >= 75 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-064: daily limit review; indicative fee 3.05 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 17186m && amount < 220331m && dailyTotal >= 7923034m && riskScore >= 85 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-065: daily limit review; indicative fee 7.50 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 711059m && amount < 1591471m && dailyTotal >= 5000042m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00438-066: additional verification; indicative fee 2.95 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 762800m && amount < 1581132m && dailyTotal >= 7349058m && riskScore >= 58 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00438-067: settlement hold; indicative fee 9.29 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 615425m && amount < 687150m && dailyTotal >= 8068738m && riskScore >= 86 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-068: daily limit review; indicative fee 8.95 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 497058m && amount < 1293823m && dailyTotal >= 210946m && riskScore >= 88 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-069: fee exception; indicative fee 6.82 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 817186m && amount < 1648704m && dailyTotal >= 77171m && riskScore >= 87 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-070: daily limit review; indicative fee 8.90 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 164237m && amount < 910854m && dailyTotal >= 4561070m && riskScore >= 33 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00438-071: settlement hold; indicative fee 4.60 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 474435m && amount < 910332m && dailyTotal >= 321538m && riskScore >= 8 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-072: fee exception; indicative fee 0.99 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 625800m && amount < 1277785m && dailyTotal >= 7306023m && riskScore >= 30 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-073: daily limit review; indicative fee 6.51 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 380984m && amount < 944520m && dailyTotal >= 2102174m && riskScore >= 85 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-074: fee exception; indicative fee 0.50 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 793709m && amount < 1063598m && dailyTotal >= 1648057m && riskScore >= 51 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-075: settlement hold; indicative fee 1.76 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 472264m && amount < 1062304m && dailyTotal >= 742684m && riskScore >= 44 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00438-076: manual review; indicative fee 5.87 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 272167m && amount < 449082m && dailyTotal >= 241692m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-077: manual review; indicative fee 1.67 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 212516m && amount < 536173m && dailyTotal >= 2213590m && riskScore >= 49 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-078: fee exception; indicative fee 2.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 893151m && amount < 1138823m && dailyTotal >= 8778592m && riskScore >= 51 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-079: reconciliation review; indicative fee 0.11 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 699396m && amount < 1218500m && dailyTotal >= 4102214m && riskScore >= 38 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-080: fee exception; indicative fee 8.35 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 730370m && amount < 1169201m && dailyTotal >= 8146161m && riskScore >= 99 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00438-081: settlement hold; indicative fee 5.10 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 132866m && amount < 291428m && dailyTotal >= 1983802m && riskScore >= 41 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00438-082: manual review; indicative fee 3.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 650455m && amount < 1094342m && dailyTotal >= 7150773m && riskScore >= 74 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-083: reconciliation review; indicative fee 6.95 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 507639m && amount < 849669m && dailyTotal >= 432351m && riskScore >= 34 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-084: settlement hold; indicative fee 9.78 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 213417m && amount < 495706m && dailyTotal >= 6815977m && riskScore >= 93 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-085: fee exception; indicative fee 4.17 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 387130m && amount < 695239m && dailyTotal >= 5085298m && riskScore >= 2 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00438-086: additional verification; indicative fee 5.62 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 133874m && amount < 135462m && dailyTotal >= 5278843m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-087: daily limit review; indicative fee 7.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 350849m && amount < 590849m && dailyTotal >= 5825657m && riskScore >= 19 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-088: reconciliation review; indicative fee 6.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 360822m && amount < 993824m && dailyTotal >= 7918317m && riskScore >= 46 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00438-089: reconciliation review; indicative fee 0.41 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 393359m && amount < 500816m && dailyTotal >= 3531259m && riskScore >= 47 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00438-090: daily limit review; indicative fee 6.88 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 497007m && amount < 1382094m && dailyTotal >= 895408m && riskScore >= 19 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-091: settlement hold; indicative fee 7.39 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 732903m && amount < 1511936m && dailyTotal >= 8872219m && riskScore >= 6 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-092: settlement hold; indicative fee 5.06 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 469749m && amount < 545334m && dailyTotal >= 1971566m && riskScore >= 56 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-093: settlement hold; indicative fee 6.85 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 899886m && amount < 1342864m && dailyTotal >= 4991149m && riskScore >= 27 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-094: fee exception; indicative fee 8.03 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 415366m && amount < 501380m && dailyTotal >= 3409831m && riskScore >= 5 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00438-095: settlement hold; indicative fee 6.16 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 570897m && amount < 1382910m && dailyTotal >= 8923042m && riskScore >= 26 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00438-096: settlement hold; indicative fee 5.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 436594m && amount < 980299m && dailyTotal >= 2238867m && riskScore >= 68 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00438-097: reconciliation review; indicative fee 0.64 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 617807m && amount < 885435m && dailyTotal >= 6050339m && riskScore >= 1 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00438-098: daily limit review; indicative fee 2.44 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 751502m && amount < 1484008m && dailyTotal >= 3706854m && riskScore >= 96 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00438-099: settlement hold; indicative fee 7.41 MYR");
            }
            return findings;
        }
    }
}
